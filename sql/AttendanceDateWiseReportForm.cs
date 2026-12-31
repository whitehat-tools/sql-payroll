using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace sql
{
    public partial class AttendanceReportForm : Form
    {
        private string connectionString = "Data Source=mydb.db";

        public AttendanceReportForm()
        {
            InitializeComponent();
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;

            LoadEmployees();
            LoadAllAttendance();
        }

        private void LoadEmployees()
        {
            cmbUsers.Items.Clear();

            using var con = new SqliteConnection(connectionString);
            con.Open();

            using var cmd = new SqliteCommand("SELECT Id, Name FROM Employees ORDER BY Name", con);
            using var reader = cmd.ExecuteReader();

            cmbUsers.Items.Add(new ComboBoxItem("ALL EMPLOYEES", 0));

            while (reader.Read())
                cmbUsers.Items.Add(new ComboBoxItem(reader["Name"].ToString(), Convert.ToInt32(reader["Id"])));

            cmbUsers.SelectedIndex = 0;
        }

        private void LoadAllAttendance()
        {
            using var con = new SqliteConnection(connectionString);
            con.Open();

            string query = @"
                SELECT e.Name Employee, a.Date, a.InTime, a.OutTime
                FROM Attendance a
                JOIN Employees e ON a.EmployeeId = e.Id
                ORDER BY e.Name, a.Date";

            DataTable dt = new DataTable();
            dt.Load(new SqliteCommand(query, con).ExecuteReader());
            dgvReport.DataSource = dt;
            HighlightAndSummarize(dt);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var emp = (ComboBoxItem)cmbUsers.SelectedItem;

            using var con = new SqliteConnection(connectionString);
            con.Open();

            string query = @"
            SELECT e.Name Employee, a.Date, a.InTime, a.OutTime
            FROM Attendance a
            JOIN Employees e ON a.EmployeeId = e.Id
            WHERE
            date(substr(a.Date,7,4)||'-'||substr(a.Date,4,2)||'-'||substr(a.Date,1,2))
            BETWEEN date(@from) AND date(@to)
            AND (@empId = 0 OR e.Id = @empId)
            AND (@absentOnly = 0 OR a.InTime IS NULL OR a.InTime = '')
            ORDER BY e.Name, a.Date";

            using var cmd = new SqliteCommand(query, con);
            cmd.Parameters.AddWithValue("@from", dtpFrom.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@to", dtpTo.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@empId", emp.Value);
            cmd.Parameters.AddWithValue("@absentOnly", chkAbsentOnly.Checked ? 1 : 0);

            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            dgvReport.DataSource = dt;
            HighlightAndSummarize(dt);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel File (*.csv)|*.csv",
                FileName = "AttendanceReport.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewColumn col in dgvReport.Columns)
                sb.Append(col.HeaderText + ",");

            sb.Length--;
            sb.AppendLine();

            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                    sb.Append(cell.Value?.ToString() + ",");

                sb.Length--;
                sb.AppendLine();
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Excel Export Successful");
        }

        private void HighlightAndSummarize(DataTable dt)
        {
            int absent = 0;

            foreach (DataGridViewRow r in dgvReport.Rows)
            {
                if (r.Cells["InTime"].Value == null || r.Cells["InTime"].Value.ToString() == "")
                {
                    r.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                    absent++;
                }
            }

            lblSummary.Text =
                $"Total: {dt.Rows.Count} | Present: {dt.Rows.Count - absent} | Absent: {absent}";
        }

        private class ComboBoxItem
        {
            public string Text { get; }
            public int Value { get; }
            public ComboBoxItem(string t, int v) { Text = t; Value = v; }
            public override string ToString() => Text;
        }
    }
}
