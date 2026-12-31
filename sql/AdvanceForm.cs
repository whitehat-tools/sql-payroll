using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace sql
{
    public partial class AdvanceForm : Form
    {
        private string connectionString = "Data Source=mydb.db";

        public AdvanceForm()
        {
            InitializeComponent();
            CreateAdvanceTable();
        }

        private void CreateAdvanceTable()
        {
            using (var con = new SqliteConnection(connectionString))
            {
                con.Open();
                string query = @"CREATE TABLE IF NOT EXISTS Advance (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    EmployeeId INTEGER NOT NULL,
                                    [Date] TEXT NOT NULL,
                                    Advance REAL,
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
                                 IFNULL(a.Advance, 0) as Advance
                                 FROM Employees e
                                 LEFT JOIN Advance a 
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

        private void SaveAdvance(DateTime selectedDate)
        {
            using (var con = new SqliteConnection(connectionString))
            {
                con.Open();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    if (!int.TryParse(row.Cells["Id"].Value?.ToString(), out int empId))
                        continue;

                    string advanceStr = row.Cells["Advance"].Value?.ToString() ?? "0";
                    double.TryParse(advanceStr, out double advance);

                    string checkQuery = "SELECT COUNT(*) FROM Advance WHERE EmployeeId=@EmployeeId AND Date=@Date";
                    using (var checkCmd = new SqliteCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@EmployeeId", empId);
                        checkCmd.Parameters.AddWithValue("@Date", selectedDate.ToString("dd-MM-yyyy"));
                        long count = (long)checkCmd.ExecuteScalar();

                        if (count == 0)
                        {
                            string insertQuery = "INSERT INTO Advance (EmployeeId, Date, Advance) VALUES (@EmployeeId, @Date, @Advance)";
                            using (var cmd = new SqliteCommand(insertQuery, con))
                            {
                                cmd.Parameters.AddWithValue("@EmployeeId", empId);
                                cmd.Parameters.AddWithValue("@Date", selectedDate.ToString("dd-MM-yyyy"));
                                cmd.Parameters.AddWithValue("@Advance", advance);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string updateQuery = "UPDATE Advance SET Advance=@Advance WHERE EmployeeId=@EmployeeId AND Date=@Date";
                            using (var cmd = new SqliteCommand(updateQuery, con))
                            {
                                cmd.Parameters.AddWithValue("@EmployeeId", empId);
                                cmd.Parameters.AddWithValue("@Date", selectedDate.ToString("dd-MM-yyyy"));
                                cmd.Parameters.AddWithValue("@Advance", advance);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }

            MessageBox.Show("Advance saved successfully ✅", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadEmployees(selectedDate);
        }

        private void AdvanceForm_Load(object sender, EventArgs e)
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
            SaveAdvance(dateTimePicker1.Value);
        }
    }
}
