using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace sql
{
    public partial class AttendanceForm : Form
    {
        private string connectionString = "Data Source=mydb.db";

        public AttendanceForm()
        {
            InitializeComponent();
            CreateAttendanceTable();
        }

        private void CreateAttendanceTable()
        {
            using (var con = new SqliteConnection(connectionString))
            {
                con.Open();
                string query = @"CREATE TABLE IF NOT EXISTS Attendance (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    EmployeeId INTEGER NOT NULL,
                                    [Date] TEXT NOT NULL,
                                    InTime TEXT,
                                    OutTime TEXT,
                                    FOREIGN KEY(EmployeeId) REFERENCES Employees(Id)
                                );";
                using (var cmd = new SqliteCommand(query, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void LoadEmployees(DateTime selectedDate)
        {
            using (var con = new SqliteConnection(connectionString))
            {
                con.Open();
                string query = @"SELECT e.Id, e.Name, e.Salary,
                                 IFNULL(a.Date, @Date) as Date,
                                 IFNULL(a.InTime, '') as InTime,
                                 IFNULL(a.OutTime, '') as OutTime
                                 FROM Employees e
                                 LEFT JOIN Attendance a 
                                    ON e.Id = a.EmployeeId 
                                    AND a.Date = @Date
                                 ORDER BY e.Id ASC";

                using (var cmd = new SqliteCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Date", selectedDate.ToString("dd-MM-yyyy"));
                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dataGridView1.DataSource = dt;
                    }
                }
            }

            dataGridView1.ClearSelection();
        }

        private void SaveAttendance(DateTime selectedDate)
        {
            using (var con = new SqliteConnection(connectionString))
            {
                con.Open();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    if (!int.TryParse(row.Cells["Id"].Value?.ToString(), out int empId))
                        continue;

                    string inTime = row.Cells["InTime"].Value?.ToString() ?? "";
                    string outTime = row.Cells["OutTime"].Value?.ToString() ?? "";

                    string checkQuery = "SELECT COUNT(*) FROM Attendance WHERE EmployeeId=@EmployeeId AND Date=@Date";
                    using (var checkCmd = new SqliteCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@EmployeeId", empId);
                        checkCmd.Parameters.AddWithValue("@Date", selectedDate.ToString("dd-MM-yyyy"));
                        long count = (long)checkCmd.ExecuteScalar();

                        if (count == 0)
                        {
                            string insertQuery = "INSERT INTO Attendance (EmployeeId, Date, InTime, OutTime) VALUES (@EmployeeId, @Date, @InTime, @OutTime)";
                            using (var cmd = new SqliteCommand(insertQuery, con))
                            {
                                cmd.Parameters.AddWithValue("@EmployeeId", empId);
                                cmd.Parameters.AddWithValue("@Date", selectedDate.ToString("dd-MM-yyyy"));
                                cmd.Parameters.AddWithValue("@InTime", inTime);
                                cmd.Parameters.AddWithValue("@OutTime", outTime);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string updateQuery = "UPDATE Attendance SET InTime=@InTime, OutTime=@OutTime WHERE EmployeeId=@EmployeeId AND Date=@Date";
                            using (var cmd = new SqliteCommand(updateQuery, con))
                            {
                                cmd.Parameters.AddWithValue("@EmployeeId", empId);
                                cmd.Parameters.AddWithValue("@Date", selectedDate.ToString("dd-MM-yyyy"));
                                cmd.Parameters.AddWithValue("@InTime", inTime);
                                cmd.Parameters.AddWithValue("@OutTime", outTime);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }

            MessageBox.Show("Attendance saved successfully ✅", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadEmployees(selectedDate);
        }

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now.Date;
            LoadEmployees(dateTimePicker1.Value);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            LoadEmployees(dateTimePicker1.Value);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveAttendance(dateTimePicker1.Value);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Now;
            DateTime firstDay = new DateTime(today.Year, today.Month, 1);
            DateTime lastDay = firstDay.AddMonths(1).AddDays(-1);

            using (var con = new SqliteConnection(connectionString))
            {
                con.Open();

                // Get all employees
                string empQuery = "SELECT Id FROM Employees";
                using (var empCmd = new SqliteCommand(empQuery, con))
                using (var reader = empCmd.ExecuteReader())
                {
                    var employees = new System.Collections.Generic.List<int>();
                    while (reader.Read())
                    {
                        employees.Add(reader.GetInt32(0));
                    }

                    // Loop through each day of the month
                    for (DateTime date = firstDay; date <= lastDay; date = date.AddDays(1))
                    {
                        if (date.DayOfWeek != DayOfWeek.Sunday)
                            continue; // skip non-Sundays, only process Sundays

                        foreach (int empId in employees)
                        {
                            // Check if attendance already exists
                            string checkQuery = "SELECT COUNT(*) FROM Attendance WHERE EmployeeId=@EmployeeId AND Date=@Date";
                            using (var checkCmd = new SqliteCommand(checkQuery, con))
                            {
                                checkCmd.Parameters.AddWithValue("@EmployeeId", empId);
                                checkCmd.Parameters.AddWithValue("@Date", date.ToString("dd-MM-yyyy"));
                                long count = (long)checkCmd.ExecuteScalar();

                                if (count == 0)
                                {
                                    // Insert default attendance for Sunday
                                    string insertQuery = "INSERT INTO Attendance (EmployeeId, Date, InTime, OutTime) VALUES (@EmployeeId, @Date, @InTime, @OutTime)";
                                    using (var cmd = new SqliteCommand(insertQuery, con))
                                    {
                                        cmd.Parameters.AddWithValue("@EmployeeId", empId);
                                        cmd.Parameters.AddWithValue("@Date", date.ToString("dd-MM-yyyy"));
                                        cmd.Parameters.AddWithValue("@InTime", "09:00");   // default InTime
                                        cmd.Parameters.AddWithValue("@OutTime", "21:00");  // default OutTime
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }
                    }
                }
            }

            MessageBox.Show("Attendance for Sundays of current month auto-filled ✅", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadEmployees(dateTimePicker1.Value); // refresh view
        }
    }
}
