using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace sql
{
    public partial class Form1 : Form
    {
        DatabaseHelper db = new DatabaseHelper();
        private Label lblTicker; // Label declaration
        private System.Windows.Forms.Timer tickerTimer; // Specify Forms Timer

        public Form1()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            InitializeTicker();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Form ke andar jitne bhi TextBox hain unhe loop karenge
            var values = new Dictionary<string, string>();

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox tb)
                {
                    // Column ensure kar do (safe)
                    db.AddColumnIfNotExists(tb.Name);

                    // Duplicate check
                    if (!values.ContainsKey(tb.Name))
                        values.Add(tb.Name, tb.Text);
                }
            }

            // Insert karo
            db.InsertData(values);

            MessageBox.Show("Data Saved Successfully!");
        }

        public class DatabaseHelper
        {
            private string connectionString = "Data Source=mydb.db";

            public DatabaseHelper()
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();

                // Base table create karo
                string createTable = "CREATE TABLE IF NOT EXISTS UserInputs (Id INTEGER PRIMARY KEY AUTOINCREMENT)";
                using var cmd = new SqliteCommand(createTable, connection);
                cmd.ExecuteNonQuery();
            }

            public void AddColumnIfNotExists(string columnName)
            {
                if (string.IsNullOrWhiteSpace(columnName)) return;

                using var connection = new SqliteConnection(connectionString);
                connection.Open();

                string checkColumn = "PRAGMA table_info(UserInputs);";
                using var cmd = new SqliteCommand(checkColumn, connection);
                using var reader = cmd.ExecuteReader();

                bool exists = false;
                while (reader.Read())
                {
                    if (reader["name"].ToString() == columnName)
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    // Safe column name with brackets
                    string alterTable = $"ALTER TABLE UserInputs ADD COLUMN [{columnName}] TEXT";
                    using var alterCmd = new SqliteCommand(alterTable, connection);
                    alterCmd.ExecuteNonQuery();
                }
            }

            public void InsertData(Dictionary<string, string> values)
            {
                if (values == null || values.Count == 0) return;

                using var connection = new SqliteConnection(connectionString);
                connection.Open();

                var columns = string.Join(",", values.Keys.Select(k => $"[{k}]"));
                var parameters = string.Join(",", values.Keys.Select(k => "@" + k));

                string insertQuery = $"INSERT INTO UserInputs ({columns}) VALUES ({parameters})";
                using var cmd = new SqliteCommand(insertQuery, connection);

                foreach (var kv in values)
                {
                    cmd.Parameters.AddWithValue("@" + kv.Key, kv.Value);
                }

                cmd.ExecuteNonQuery();
            }
        }

        private void employeeCreationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var emp = new Employee();
            emp.MdiParent = this;   // Yeh form ab Form1 ke andar hi open hoga
            emp.Show();
        }

        private void inOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var emp = new AttendanceForm();
            emp.MdiParent = this;
            emp.Show();
        }

        private void advanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var emp = new AdvanceForm();
            emp.MdiParent = this;
            emp.Show();

        }

        private void finalReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var emp = new ReportForm();
            emp.MdiParent = this;
            emp.Show();

        }

        private void overTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var emp = new OvertimeForm();
            emp.MdiParent = this;
            emp.Show();
        }

        private void paymentSheetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var emp = new SignSheetForm())
            {
                emp.ShowDialog();
            }
        }


        private void InitializeTicker()
        {
            // Label setup
            lblTicker = new Label();
            lblTicker.Text = "   Powered by DEEP   ";
            lblTicker.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTicker.ForeColor = Color.Black;
            lblTicker.BackColor = Color.LightBlue;
            lblTicker.AutoSize = true;

            // Start from right side
            lblTicker.Left = this.ClientSize.Width;

            // 🔒 Always at bottom
            lblTicker.Top = this.ClientSize.Height - lblTicker.Height - 5;

            // Anchor to bottom
            lblTicker.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            this.Controls.Add(lblTicker);

            // Timer
            tickerTimer = new System.Windows.Forms.Timer();
            tickerTimer.Interval = 30;
            tickerTimer.Tick += TickerTimer_Tick;
            tickerTimer.Start();
        }

        private void TickerTimer_Tick(object sender, EventArgs e)
        {
            lblTicker.Left -= 2;

            // Reset when text goes out of screen
            if (lblTicker.Right < 0)
            {
                lblTicker.Left = this.ClientSize.Width;
            }
        }

        // 👇 VERY IMPORTANT: resize hone par bhi bottom pe rahe
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (lblTicker != null)
            {
                lblTicker.Top = this.ClientSize.Height - lblTicker.Height - 5;
            }
        }

        private void deepToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var resetForm = new AdminResetForm();
            resetForm.MdiParent = this; // optional, if you want MDI
            resetForm.Show();
        }

        private void advanceReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var resetForm = new AdvanceReportForm();
            resetForm.MdiParent = this; // optional, if you want MDI
            resetForm.Show();
        }

        private void attendanceReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var rpt = new AttendanceReportForm
();
            rpt.MdiParent = this;
            rpt.Show();
        }
    }
}
