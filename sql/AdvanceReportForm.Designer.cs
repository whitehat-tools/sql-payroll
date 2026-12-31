using System;
using System.Drawing;
using System.Windows.Forms;

namespace sql
{
    partial class AdvanceReportForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblUser;
        private ComboBox cmbUsers;
        private Label lblFrom, lblTo;
        private DateTimePicker dtpFrom, dtpTo;
        private Button btnSearch;
        private DataGridView dgvReport;
        private Label lblTotal;   // ✅ Declare here

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblUser = new Label();
            cmbUsers = new ComboBox();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnSearch = new Button();
            dgvReport = new DataGridView();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // lblUser
            // 
            lblUser.Location = new Point(20, 16);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(120, 23);
            lblUser.TabIndex = 0;
            lblUser.Text = "Select Employee:";
            // 
            // cmbUsers
            // 
            cmbUsers.Location = new Point(140, 15);
            cmbUsers.Name = "cmbUsers";
            cmbUsers.Size = new Size(200, 23);
            cmbUsers.TabIndex = 1;
            // 
            // lblFrom
            // 
            lblFrom.Location = new Point(355, 16);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(42, 23);
            lblFrom.TabIndex = 2;
            lblFrom.Text = "From:";
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(410, 15);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(120, 23);
            dtpFrom.TabIndex = 3;
            // 
            // lblTo
            // 
            lblTo.Location = new Point(550, 16);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(34, 23);
            lblTo.TabIndex = 4;
            lblTo.Text = "To:";
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(590, 15);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(120, 23);
            dtpTo.TabIndex = 5;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DarkBlue;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(20, 60);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(120, 35);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.Location = new Point(20, 110);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.Size = new Size(740, 300);
            dgvReport.TabIndex = 7;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(20, 430);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(300, 23);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "Total Advance: 0.00";
            // 
            // AdvanceReportForm
            // 
            ClientSize = new Size(784, 461);
            Controls.Add(lblUser);
            Controls.Add(cmbUsers);
            Controls.Add(lblFrom);
            Controls.Add(dtpFrom);
            Controls.Add(lblTo);
            Controls.Add(dtpTo);
            Controls.Add(btnSearch);
            Controls.Add(dgvReport);
            Controls.Add(lblTotal);
            Name = "AdvanceReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Advance Report";
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }
    }
}
