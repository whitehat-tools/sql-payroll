using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace sql
{
    public partial class SignSheetForm : Form
    {
        private readonly string connectionString = "Data Source=mydb.db";

        public SignSheetForm()
        {
            InitializeComponent();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var dt = GetEmployees();

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Sign Sheet Form");

                // Heading Row
                ws.Cell(1, 1).Value = "Employee Name";
                ws.Cell(1, 2).Value = "Salary";
                ws.Cell(1, 3).Value = "Payment";
                ws.Cell(1, 4).Value = "Sign";

                // Data Rows
                int row = 2;
                foreach (DataRow dr in dt.Rows)
                {
                    ws.Cell(row, 1).Value = dr["Name"].ToString();   // Employee Name
                    ws.Cell(row, 2).Value = dr["Salary"].ToString(); // Salary
                    ws.Cell(row, 3).Value = ""; // blank payment
                    ws.Cell(row, 4).Value = ""; // blank sign
                    row++;
                }

                ws.Columns().AdjustToContents();

                // Save Dialog
                using (SaveFileDialog sfd = new SaveFileDialog()
                {
                    Filter = "Excel Files|*.xlsx",
                    FileName = "SignSheet.xlsx"
                })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        wb.SaveAs(sfd.FileName);
                        MessageBox.Show("Report exported successfully!");
                    }
                }
            }
        }

        private DataTable GetEmployees()
        {
            var dt = new DataTable();
            using var con = new SqliteConnection(connectionString);
            con.Open();
            // ✅ Salary भी साथ select करो
            string q = "SELECT Name, Salary FROM Employees ORDER BY Name";
            using var cmd = new SqliteCommand(q, con);
            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }
    }
}
