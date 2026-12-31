using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace sql
{
    public partial class Employee : Form
    {
        private string connectionString = "Data Source=mydb.db";

        public Employee()
        {
            InitializeComponent();
            CreateDatabase();
            lblId.Text = string.Empty;
        }

        // ✅ Save / Update
        private void button1_Click(object sender, EventArgs e)
        {

            string name = txtName.Text.Trim();
            // Duty Start Time
            string dutyStart = dtpDutyTime.Value.ToString("HH:mm");
            // Duty End Time
            string dutyEnd = dateTimePicker1.Value.ToString("HH:mm");
            string skipMin = txtSkipMin.Text.Trim();
            string salary = txtSalary.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a name!");
                return;
            }

            int id;
            bool isUpdate = int.TryParse(lblId.Text?.Trim(), out id) && id > 0;

            using (var con = new SqliteConnection(connectionString))
            {
                con.Open();
                using (var tran = con.BeginTransaction())
                {
                    try
                    {
                        SqliteCommand cmd;
                        if (!isUpdate) // INSERT
                        {
                            string insertQuery = @"INSERT INTO Employees (Name, DutyTimein, DutyTime, SkipMin, Salary)
                                                   VALUES (@Name, @DutyTimein, @DutyTime, @SkipMin, @Salary)";
                            cmd = new SqliteCommand(insertQuery, con, tran);
                            cmd.Parameters.AddWithValue("@Name", name);
                            cmd.Parameters.AddWithValue("@DutyTimein", dutyStart);
                            cmd.Parameters.AddWithValue("@DutyTime", dutyEnd);
                            cmd.Parameters.AddWithValue("@SkipMin", string.IsNullOrEmpty(skipMin) ? (object)DBNull.Value : Convert.ToInt32(skipMin));
                            cmd.Parameters.AddWithValue("@Salary", string.IsNullOrEmpty(salary) ? (object)DBNull.Value : Convert.ToDecimal(salary));
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Employee Saved Successfully!");
                        }
                        else // UPDATE
                        {
                            string updateQuery = @"UPDATE Employees
                                                   SET Name=@Name, DutyTimein=@DutyTimein, DutyTime=@DutyTime,
                                                       SkipMin=@SkipMin, Salary=@Salary
                                                   WHERE Id=@Id";
                            cmd = new SqliteCommand(updateQuery, con, tran);
                            cmd.Parameters.AddWithValue("@Name", name);
                            cmd.Parameters.AddWithValue("@DutyTimein", dutyStart);
                            cmd.Parameters.AddWithValue("@DutyTime", dutyEnd);
                            cmd.Parameters.AddWithValue("@SkipMin", string.IsNullOrEmpty(skipMin) ? (object)DBNull.Value : Convert.ToInt32(skipMin));
                            cmd.Parameters.AddWithValue("@Salary", string.IsNullOrEmpty(salary) ? (object)DBNull.Value : Convert.ToDecimal(salary));
                            cmd.Parameters.AddWithValue("@Id", id);
                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("Employee Updated Successfully!");
                            }
                            else
                            {
                                MessageBox.Show("No record found to update.");
                            }
                        }
                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                }
            }
            LoadData();
            ClearForm();
        }

        // ✅ Clear form fields
        private void ClearForm()
        {
            txtName.Clear();
            txtSkipMin.Clear();
            txtSalary.Clear();
            dtpDutyTime.Value = DateTime.Now;
            dateTimePicker1.Value = DateTime.Now;
            lblId.Text = "";
        }

        // ✅ DoubleClick → select row
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                lblId.Text = row.Cells["Id"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();

                // FIX: Parse time string correctly and set DateTimePicker value
                string dutyTimein = row.Cells["DutyTimein"].Value?.ToString();
                string dutyTime = row.Cells["DutyTime"].Value?.ToString();

                if (!string.IsNullOrEmpty(dutyTimein))
                {
                    DateTime timeIn = DateTime.ParseExact(dutyTimein, "HH:mm", null);
                    dtpDutyTime.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, timeIn.Hour, timeIn.Minute, 0);
                }

                if (!string.IsNullOrEmpty(dutyTime))
                {
                    DateTime timeOut = DateTime.ParseExact(dutyTime, "HH:mm", null);
                    dateTimePicker1.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, timeOut.Hour, timeOut.Minute, 0);
                }

                txtSkipMin.Text = row.Cells["SkipMin"].Value?.ToString() ?? "";
                txtSalary.Text = row.Cells["Salary"].Value?.ToString() ?? "";
            }
        }

        // ✅ Form Load → load grid
        private void Employee_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // ✅ Database Create
        private void CreateDatabase()
        {
            using (var con = new SqliteConnection(connectionString))
            {
                con.Open();
                string createTable = @"CREATE TABLE IF NOT EXISTS Employees (
                                         Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                         Name TEXT NOT NULL,
                                         DutyTimein TEXT,
                                         DutyTime TEXT,
                                         SkipMin INTEGER,
                                         Salary REAL
                                       );";
                using (var cmd = new SqliteCommand(createTable, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ✅ Grid Load
        private void LoadData()
        {
            using (var con = new SqliteConnection(connectionString))
            {
                con.Open();
                string query = "SELECT Id, Name, DutyTimein, DutyTime, SkipMin, Salary FROM Employees ORDER BY Id DESC";
                using (var cmd = new SqliteCommand(query, con))
                using (var reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.AutoGenerateColumns = true;
                    dataGridView1.DataSource = dt;
                }
            }
            dataGridView1.ClearSelection();
        }

        // ✅ Delete
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblId.Text))
            {
                MessageBox.Show("Please double-click a record to select before deleting.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this employee?",
                                                 "Confirm Delete",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (var con = new SqliteConnection(connectionString))
                {
                    con.Open();
                    using (var tran = con.BeginTransaction())
                    {
                        try
                        {
                            string deleteQuery = "DELETE FROM Employees WHERE Id = @Id";
                            using (var cmd = new SqliteCommand(deleteQuery, con, tran))
                            {
                                cmd.Parameters.AddWithValue("@Id", lblId.Text);
                                cmd.ExecuteNonQuery();
                            }
                            tran.Commit();
                            MessageBox.Show("Employee Deleted Successfully!");
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            MessageBox.Show("An error occurred: " + ex.Message);
                        }
                    }
                }
                ClearForm();
                LoadData();
            }
        }
    }
}
