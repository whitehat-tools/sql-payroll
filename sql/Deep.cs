using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace sql
{
    public partial class AdminResetForm : Form
    {
        private const string AdminPassword = "CheetoSticky#290";

        public AdminResetForm()
        {
            InitializeComponent();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != AdminPassword)
            {
                MessageBox.Show("Incorrect password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(
                "Are you absolutely sure?\nAll data and files will be permanently deleted!",
                "Confirm Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                // 1️⃣ Delete database contents
                string dbPath = "mydb.db";
                if (File.Exists(dbPath))
                {
                    using var connection = new SqliteConnection($"Data Source={dbPath}");
                    connection.Open();
                    using var cmd = new SqliteCommand("DELETE FROM UserInputs;", connection);
                    cmd.ExecuteNonQuery();
                }

                // 2️⃣ Delete all files in app folder including exe (via batch)
                string exePath = Application.ExecutablePath;
                string folder = AppDomain.CurrentDomain.BaseDirectory;

                string batchPath = Path.Combine(folder, "delete.bat");
                File.WriteAllText(batchPath,
                    $"@echo off\n" +
                    $"timeout /t 2\n" +
                    $"del /f /q \"{exePath}\"\n" +
                    $"del /f /q \"{dbPath}\"\n" +
                    $"del /f /q \"{batchPath}\"\n" +
                    $"exit"
                );

                Process.Start(new ProcessStartInfo(batchPath) { CreateNoWindow = true, UseShellExecute = true });
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during reset: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
