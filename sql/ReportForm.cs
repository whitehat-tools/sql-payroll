using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace sql
{
    public partial class ReportForm : Form
    {
        private readonly string connectionString = "Data Source=mydb.db";

        public ReportForm()
        {
            InitializeComponent();
            this.Load += ReportForm_Load;
        }

        private void ReportForm_Load(object? sender, EventArgs e)
        {
            var now = DateTime.Now;
            dtFrom.Value = new DateTime(now.Year, now.Month, 1);
            dtTo.Value = new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));
            GenerateReport();
        }

        private void btnLoad_Click(object? sender, EventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            var from = dtFrom.Value.Date;
            var to = dtTo.Value.Date;

            if (to < from)
            {
                MessageBox.Show("To date must be after From date.");
                return;
            }

            // Ensure ledger exists and fill previous months (so Opening can be calculated)
            EnsureMonthlyLedgerExists();
            BackfillMonthlyLedgerTillPreviousMonth(from);

            var employees = LoadEmployees();

            DataTable dt = new DataTable();
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Salary", typeof(string));
            dt.Columns.Add("Opening", typeof(string));        // Opening (till last month only)
            dt.Columns.Add("Earned", typeof(string));         // current month
            dt.Columns.Add("Overtime", typeof(string));       // current month OT amount
            dt.Columns.Add("OvertimeMinutes", typeof(string));// current month OT minutes
            dt.Columns.Add("Advance", typeof(string));        // current month
            dt.Columns.Add("Closing", typeof(string));        // Closing

            foreach (var emp in employees)
            {
                // Opening from MonthlyLedger (cumulative of previous months)
                double opening = LoadOpeningBalance(emp.Id, from);

                // Current month calculations (attendance/advance/overtime)
                double totalEarned = 0;
                double overtimeAmt = 0;
                double overtimeMinutes = 0;
                double advAmt = 0;

                var attendance = LoadAttendance(emp.Id, from, to);
                double totalWorkedMinutes = 0;
                foreach (var rec in attendance)
                {
                    totalWorkedMinutes += WorkedMinutes(rec.InTime, rec.OutTime, emp.DutyStartTime, emp.DutyEndTime);
                }

                double dutyMinutes = emp.DutyEndTime.Subtract(emp.DutyStartTime).TotalMinutes;
                int totalDaysInMonth = DateTime.DaysInMonth(from.Year, from.Month);
                double dailySalary = totalDaysInMonth > 0 ? emp.Salary / totalDaysInMonth : 0;
                double perMinuteRate = dutyMinutes > 0 ? dailySalary / dutyMinutes : 0;

                totalEarned = Round2(totalWorkedMinutes * perMinuteRate);

                overtimeMinutes = LoadOvertimeMinutes(emp.Id, from, to);
                overtimeAmt = Round2(overtimeMinutes * perMinuteRate);

                advAmt = LoadAdvance(emp.Id, from, to);

                double closing = Round2(opening + totalEarned + overtimeAmt - advAmt);

                dt.Rows.Add(
                    emp.Name,
                    emp.Salary.ToString("F2"),
                    opening.ToString("F2"),
                    totalEarned.ToString("F2"),
                    overtimeAmt.ToString("F2"),
                    overtimeMinutes.ToString("F0"),
                    advAmt.ToString("F2"),
                    closing.ToString("F2")
                );
            }

            dataGridView1.DataSource = dt;
        }

        // ---------- Models ----------
        private class EmployeeRow
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
            public double Salary { get; set; }
            public TimeSpan DutyStartTime { get; set; }
            public TimeSpan DutyEndTime { get; set; }
        }

        private struct AttRow
        {
            public DateTime Date;
            public string? InTime;
            public string? OutTime;
        }

        // ---------- Schema & Backfill ----------
        private void EnsureMonthlyLedgerExists()
        {
            using var con = new SqliteConnection(connectionString);
            con.Open();

            string sql = @"
CREATE TABLE IF NOT EXISTS MonthlyLedger (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    EmployeeId INTEGER NOT NULL,
    Year INTEGER NOT NULL,
    Month INTEGER NOT NULL,
    Earned REAL NOT NULL DEFAULT 0,
    OvertimeMinutes REAL NOT NULL DEFAULT 0,
    OvertimeAmount REAL NOT NULL DEFAULT 0,
    Advance REAL NOT NULL DEFAULT 0,
    UNIQUE(EmployeeId, Year, Month)
);
";
            using var cmd = new SqliteCommand(sql, con);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Backfill ledger for all employees from earliest data up to (fromDate - 1 day).
        /// This ensures opening balance comes purely from previous months.
        /// </summary>
        private void BackfillMonthlyLedgerTillPreviousMonth(DateTime fromDate)
        {
            // Build range: up to previous month end
            var prevMonthEnd = new DateTime(fromDate.Year, fromDate.Month, 1).AddDays(-1);
            if (prevMonthEnd < new DateTime(2000, 1, 1)) return; // nothing to do

            var employees = LoadEmployees();

            // Find earliest date among Attendance/Advance/Overtime (properly)
            DateTime? minDate = GetEarliestDataDate();
            if (minDate == null || minDate > prevMonthEnd) return;

            // Iterate months from minDate to prevMonthEnd (inclusive)
            var iter = new DateTime(minDate.Value.Year, minDate.Value.Month, 1);
            while (iter <= new DateTime(prevMonthEnd.Year, prevMonthEnd.Month, 1))
            {
                var monthStart = new DateTime(iter.Year, iter.Month, 1);
                var monthEnd = new DateTime(iter.Year, iter.Month, DateTime.DaysInMonth(iter.Year, iter.Month));

                foreach (var emp in employees)
                {
                    // Compute per-month metrics
                    var attendance = LoadAttendance(emp.Id, monthStart, monthEnd);
                    double totalWorkedMinutes = 0;
                    foreach (var rec in attendance)
                        totalWorkedMinutes += WorkedMinutes(rec.InTime, rec.OutTime, emp.DutyStartTime, emp.DutyEndTime);

                    double dutyMinutes = emp.DutyEndTime.Subtract(emp.DutyStartTime).TotalMinutes;
                    int totalDaysInMonth = DateTime.DaysInMonth(iter.Year, iter.Month);
                    double dailySalary = totalDaysInMonth > 0 ? emp.Salary / totalDaysInMonth : 0;
                    double perMinuteRate = dutyMinutes > 0 ? dailySalary / dutyMinutes : 0;

                    double earned = Round2(totalWorkedMinutes * perMinuteRate);
                    double otMinutes = LoadOvertimeMinutes(emp.Id, monthStart, monthEnd);
                    double otAmount = Round2(otMinutes * perMinuteRate);
                    double adv = LoadAdvance(emp.Id, monthStart, monthEnd);

                    UpsertMonthlyLedger(emp.Id, iter.Year, iter.Month, earned, otMinutes, otAmount, adv);
                }

                iter = iter.AddMonths(1);
            }
        }

        private void UpsertMonthlyLedger(int empId, int year, int month, double earned, double otMinutes, double otAmount, double advance)
        {
            using var con = new SqliteConnection(connectionString);
            con.Open();

            string q = @"
INSERT INTO MonthlyLedger (EmployeeId, Year, Month, Earned, OvertimeMinutes, OvertimeAmount, Advance)
VALUES (@E, @Y, @M, @Earned, @OTMin, @OTAmt, @Adv)
ON CONFLICT(EmployeeId, Year, Month) DO UPDATE SET
    Earned = excluded.Earned,
    OvertimeMinutes = excluded.OvertimeMinutes,
    OvertimeAmount = excluded.OvertimeAmount,
    Advance = excluded.Advance;
";
            using var cmd = new SqliteCommand(q, con);
            cmd.Parameters.AddWithValue("@E", empId);
            cmd.Parameters.AddWithValue("@Y", year);
            cmd.Parameters.AddWithValue("@M", month);
            cmd.Parameters.AddWithValue("@Earned", earned);
            cmd.Parameters.AddWithValue("@OTMin", otMinutes);
            cmd.Parameters.AddWithValue("@OTAmt", otAmount);
            cmd.Parameters.AddWithValue("@Adv", advance);
            cmd.ExecuteNonQuery();
        }

        private DateTime? GetEarliestDataDate()
        {
            DateTime? min = null;
            using var con = new SqliteConnection(connectionString);
            con.Open();

            // For each table, compute MIN of ISO-converted date (substr -> yyyy-mm-dd), then parse
            min = MinDate(min, GetMinDateFromTable(con, "Attendance", "Date"));
            min = MinDate(min, GetMinDateFromTable(con, "Advance", "Date"));
            min = MinDate(min, GetMinDateFromTable(con, "Overtime", "Date"));

            return min;
        }

        private static DateTime? MinDate(DateTime? a, DateTime? b)
        {
            if (a == null) return b;
            if (b == null) return a;
            return a < b ? a : b;
        }

        // Reads MIN date from a table where Date is stored as dd-MM-yyyy by converting to ISO in SQL
        private DateTime? GetMinDateFromTable(SqliteConnection con, string table, string col)
        {
            // convert dd-MM-yyyy -> yyyy-MM-dd using substr (SQLite indexes are 1-based)
            string q = $@"
SELECT MIN(substr({col},7,4) || '-' || substr({col},4,2) || '-' || substr({col},1,2)) FROM {table};
";
            using var cmd = new SqliteCommand(q, con);
            var o = cmd.ExecuteScalar();
            if (o == null || o == DBNull.Value) return null;
            var s = Convert.ToString(o);
            if (DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                return dt;
            return null;
        }

        // ---------- Loaders (by employee + date range) ----------
        private List<EmployeeRow> LoadEmployees()
        {
            var list = new List<EmployeeRow>();
            using var con = new SqliteConnection(connectionString);
            con.Open();
            string q = "SELECT Id, Name, Salary, DutyTimein, DutyTime FROM Employees ORDER BY Id";
            using var cmd = new SqliteCommand(q, con);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                int id = r.GetInt32(0);
                string name = r.IsDBNull(1) ? "" : r.GetString(1);
                double salary = r.IsDBNull(2) ? 0 : r.GetDouble(2);
                TimeSpan dutyStart = r.IsDBNull(3) ? TimeSpan.Zero : TimeSpan.Parse(r.GetString(3));
                TimeSpan dutyEnd = r.IsDBNull(4) ? TimeSpan.Zero : TimeSpan.Parse(r.GetString(4));

                list.Add(new EmployeeRow
                {
                    Id = id,
                    Name = name,
                    Salary = salary,
                    DutyStartTime = dutyStart,
                    DutyEndTime = dutyEnd
                });
            }
            return list;
        }

        // IMPORTANT: Date column is stored as dd-MM-yyyy in your tables.
        // For correct BETWEEN and filtering we convert it to yyyy-MM-dd in SQL using substr(...)
        private List<AttRow> LoadAttendance(int empId, DateTime from, DateTime to)
        {
            var list = new List<AttRow>();
            using var con = new SqliteConnection(connectionString);
            con.Open();

            string q = @"
SELECT Date, InTime, OutTime
FROM Attendance
WHERE EmployeeId=@E
  AND (substr(Date,7,4) || '-' || substr(Date,4,2) || '-' || substr(Date,1,2)) BETWEEN @F AND @T
ORDER BY (substr(Date,7,4) || '-' || substr(Date,4,2) || '-' || substr(Date,1,2));
";
            using var cmd = new SqliteCommand(q, con);
            cmd.Parameters.AddWithValue("@E", empId);
            cmd.Parameters.AddWithValue("@F", from.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@T", to.ToString("yyyy-MM-dd"));
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                string d = r.IsDBNull(0) ? "" : r.GetString(0);
                string? inT = r.IsDBNull(1) ? null : r.GetString(1);
                string? outT = r.IsDBNull(2) ? null : r.GetString(2);

                if (!DateTime.TryParseExact(d, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                    continue;

                list.Add(new AttRow { Date = date, InTime = inT, OutTime = outT });
            }
            return list;
        }

        private double LoadAdvance(int empId, DateTime from, DateTime to)
        {
            using var con = new SqliteConnection(connectionString);
            con.Open();
            string q = @"
SELECT IFNULL(SUM(Advance),0)
FROM Advance
WHERE EmployeeId=@E
  AND (substr(Date,7,4) || '-' || substr(Date,4,2) || '-' || substr(Date,1,2)) BETWEEN @F AND @T;
";
            using var cmd = new SqliteCommand(q, con);
            cmd.Parameters.AddWithValue("@E", empId);
            cmd.Parameters.AddWithValue("@F", from.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@T", to.ToString("yyyy-MM-dd"));
            var val = cmd.ExecuteScalar();
            return val == null ? 0 : Convert.ToDouble(val);
        }

        private double LoadOvertimeMinutes(int empId, DateTime from, DateTime to)
        {
            using var con = new SqliteConnection(connectionString);
            con.Open();
            string q = @"
SELECT IFNULL(SUM(Minutes),0)
FROM Overtime
WHERE EmployeeId=@E
  AND (substr(Date,7,4) || '-' || substr(Date,4,2) || '-' || substr(Date,1,2)) BETWEEN @F AND @T;
";
            using var cmd = new SqliteCommand(q, con);
            cmd.Parameters.AddWithValue("@E", empId);
            cmd.Parameters.AddWithValue("@F", from.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@T", to.ToString("yyyy-MM-dd"));
            var val = cmd.ExecuteScalar();
            return val == null ? 0 : Convert.ToDouble(val);
        }

        private double LoadOpeningBalance(int empId, DateTime from)
        {
            // Opening = SUM(Earned + OvertimeAmount - Advance) from MonthlyLedger for months < from.Month
            using var con = new SqliteConnection(connectionString);
            con.Open();
            string q = @"
SELECT 
    IFNULL(SUM(Earned),0)
  + IFNULL(SUM(OvertimeAmount),0)
  - IFNULL(SUM(Advance),0)
FROM MonthlyLedger
WHERE EmployeeId=@E
  AND (Year < @Y OR (Year=@Y AND Month < @M));
";
            using var cmd = new SqliteCommand(q, con);
            cmd.Parameters.AddWithValue("@E", empId);
            cmd.Parameters.AddWithValue("@Y", from.Year);
            cmd.Parameters.AddWithValue("@M", from.Month);
            var val = cmd.ExecuteScalar();
            return val == null ? 0 : Convert.ToDouble(val);
        }

        // ---------- Helpers ----------
        private static double WorkedMinutes(string? inTime, string? outTime, TimeSpan dutyStart, TimeSpan dutyEnd)
        {
            if (string.IsNullOrWhiteSpace(inTime) || string.IsNullOrWhiteSpace(outTime)) return 0;
            if (!TimeSpan.TryParse(inTime, out var tin)) return 0;
            if (!TimeSpan.TryParse(outTime, out var tout)) return 0;

            if (tin < dutyStart) tin = dutyStart;
            if (tout > dutyEnd) tout = dutyEnd;

            var worked = tout - tin;
            return worked.TotalMinutes > 0 ? worked.TotalMinutes : 0;
        }

        private static double Round2(double v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);

        // ---------- Export (ClosedXML) ----------
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("No data to export!");
                    return;
                }

                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Report");

                    // Header
                    for (int i = 0; i < dataGridView1.Columns.Count; i++)
                        ws.Cell(1, i + 1).Value = dataGridView1.Columns[i].HeaderText;

                    // Rows
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridView1.Columns.Count; j++)
                        {
                            ws.Cell(i + 2, j + 1).Value = dataGridView1.Rows[i].Cells[j].Value?.ToString() ?? "";
                        }
                    }

                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.Filter = "Excel Workbook|*.xlsx";
                    sfd.FileName = "Report.xlsx";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        workbook.SaveAs(sfd.FileName);
                        MessageBox.Show("Report exported successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
