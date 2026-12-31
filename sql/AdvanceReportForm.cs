using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace sql
{
    public partial class AdvanceReportForm : Form
    {
        private string connectionString = "Data Source=mydb.db";

        public AdvanceReportForm()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                cmbUsers.Items.Clear();

                using var con = new SqliteConnection(connectionString);
                con.Open();
                string query = "SELECT Id, Name FROM Employees ORDER BY Name";

                using var cmd = new SqliteCommand(query, con);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cmbUsers.Items.Add(new ComboBoxItem(reader["Name"].ToString(), Convert.ToInt32(reader["Id"])));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employees: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cmbUsers.SelectedItem == null)
            {
                MessageBox.Show("Select an employee first!");
                return;
            }

            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;

            var selectedEmp = (ComboBoxItem)cmbUsers.SelectedItem;

            try
            {
                using var con = new SqliteConnection(connectionString);
                con.Open();

                string query = @"
                    SELECT Date, Advance
                    FROM Advance
                    WHERE EmployeeId = @EmployeeId
                    AND Date BETWEEN @FromDate AND @ToDate
                    ORDER BY Date ASC";

                using var cmd = new SqliteCommand(query, con);
                cmd.Parameters.AddWithValue("@EmployeeId", selectedEmp.Value);
                cmd.Parameters.AddWithValue("@FromDate", fromDate.ToString("dd-MM-yyyy"));
                cmd.Parameters.AddWithValue("@ToDate", toDate.ToString("dd-MM-yyyy"));

                using var reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

                dgvReport.DataSource = dt;

                // ✅ Total Calculate
                double totalAdvance = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (double.TryParse(row["Advance"].ToString(), out double adv))
                        totalAdvance += adv;
                }

                lblTotal.Text = $"Total Advance: {totalAdvance:0.00}";

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No records found for selected criteria.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching report: " + ex.Message);
            }
        }

        // Helper class for ComboBox (Name + ID)
        private class ComboBoxItem
        {
            public string Text { get; }
            public int Value { get; }

            public ComboBoxItem(string text, int value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString() => Text;
        }
    }
}
