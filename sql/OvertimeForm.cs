using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace sql
{
    public partial class OvertimeForm : Form
    {
        private readonly string connectionString = "Data Source=mydb.db";

        public OvertimeForm()
        {
            InitializeComponent();
            EnsureOvertimeTable();
            LoadEmployeesGrid();
            dtpDate.ValueChanged += (s, e) => LoadEmployeesGrid(); // Refresh grid on date change
        }

        private void EnsureOvertimeTable()
        {
            using var con = new SqliteConnection(connectionString);
            con.Open();
            string q = @"
                CREATE TABLE IF NOT EXISTS Overtime (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeId INTEGER NOT NULL,
                    Date TEXT NOT NULL,
                    Minutes INTEGER NOT NULL,
                    FOREIGN KEY(EmployeeId) REFERENCES Employees(Id)
                );";
            using var cmd = new SqliteCommand(q, con);
            cmd.ExecuteNonQuery();
        }

        private void LoadEmployeesGrid()
        {
            var dt = new DataTable();
            using var con = new SqliteConnection(connectionString);
            con.Open();

            string q = @"
                SELECT e.Id, e.Name, IFNULL(o.Minutes, '') AS Minutes
                FROM Employees e
                LEFT JOIN Overtime o 
                  ON e.Id = o.EmployeeId 
                 AND o.Date = @D
                ORDER BY e.Name";

            using var cmd = new SqliteCommand(q, con);
            cmd.Parameters.AddWithValue("@D", dtpDate.Value.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);

            dataGridView1.DataSource = dt;
            dataGridView1.Columns["Id"].Visible = false;
            dataGridView1.Columns["Name"].ReadOnly = true;
            dataGridView1.Columns["Minutes"].HeaderText = "Overtime Minutes";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using var con = new SqliteConnection(connectionString);
            con.Open();
            using var tran = con.BeginTransaction();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                var id = row.Cells["Id"].Value?.ToString();
                var minutesText = row.Cells["Minutes"].Value?.ToString();

                if (string.IsNullOrWhiteSpace(id)) continue;

                string dateStr = dtpDate.Value.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);

                if (string.IsNullOrWhiteSpace(minutesText) || !int.TryParse(minutesText, out int minutes) || minutes <= 0)
                {
                    // Delete existing record if any
                    string delQuery = "DELETE FROM Overtime WHERE EmployeeId = @E AND Date = @D";
                    using var delCmd = new SqliteCommand(delQuery, con, tran);
                    delCmd.Parameters.AddWithValue("@E", id);
                    delCmd.Parameters.AddWithValue("@D", dateStr);
                    delCmd.ExecuteNonQuery();
                    continue;
                }

                // Check if record exists
                string existsQuery = "SELECT COUNT(*) FROM Overtime WHERE EmployeeId = @E AND Date = @D";
                using var existsCmd = new SqliteCommand(existsQuery, con, tran);
                existsCmd.Parameters.AddWithValue("@E", id);
                existsCmd.Parameters.AddWithValue("@D", dateStr);
                long count = (long)existsCmd.ExecuteScalar();

                if (count > 0)
                {
                    // Update existing record
                    string updateQuery = "UPDATE Overtime SET Minutes = @M WHERE EmployeeId = @E AND Date = @D";
                    using var updateCmd = new SqliteCommand(updateQuery, con, tran);
                    updateCmd.Parameters.AddWithValue("@M", minutes);
                    updateCmd.Parameters.AddWithValue("@E", id);
                    updateCmd.Parameters.AddWithValue("@D", dateStr);
                    updateCmd.ExecuteNonQuery();
                }
                else
                {
                    // Insert new record
                    string insertQuery = "INSERT INTO Overtime (EmployeeId, Date, Minutes) VALUES (@E, @D, @M)";
                    using var insertCmd = new SqliteCommand(insertQuery, con, tran);
                    insertCmd.Parameters.AddWithValue("@E", id);
                    insertCmd.Parameters.AddWithValue("@D", dateStr);
                    insertCmd.Parameters.AddWithValue("@M", minutes);
                    insertCmd.ExecuteNonQuery();
                }
            }

            tran.Commit();
            MessageBox.Show("Overtime saved successfully!");
            LoadEmployeesGrid(); // reload updated data
        }
    }
}
