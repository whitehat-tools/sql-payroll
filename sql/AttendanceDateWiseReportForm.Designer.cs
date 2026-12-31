namespace sql
{
    partial class AttendanceReportForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbUsers;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.CheckBox chkAbsentOnly;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSummary;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cmbUsers = new ComboBox();
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            btnSearch = new Button();
            btnExportExcel = new Button();
            chkAbsentOnly = new CheckBox();
            dgvReport = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblSummary = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // cmbUsers
            // 
            cmbUsers.Location = new Point(120, 15);
            cmbUsers.Name = "cmbUsers";
            cmbUsers.Size = new Size(200, 23);
            cmbUsers.TabIndex = 0;
            // 
            // dtpFrom
            // 
            dtpFrom.Location = new Point(120, 50);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(200, 23);
            dtpFrom.TabIndex = 1;
            // 
            // dtpTo
            // 
            dtpTo.Location = new Point(382, 50);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(200, 23);
            dtpTo.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(600, 45);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 28);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.Click += btnSearch_Click;
            // 
            // btnExportExcel
            // 
            btnExportExcel.Location = new Point(600, 15);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(100, 28);
            btnExportExcel.TabIndex = 4;
            btnExportExcel.Text = "Export Excel";
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // chkAbsentOnly
            // 
            chkAbsentOnly.Location = new Point(350, 15);
            chkAbsentOnly.Name = "chkAbsentOnly";
            chkAbsentOnly.Size = new Size(150, 23);
            chkAbsentOnly.TabIndex = 5;
            chkAbsentOnly.Text = "Absent Only";
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.Location = new Point(15, 90);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.Size = new Size(760, 330);
            dgvReport.TabIndex = 6;
            // 
            // label1
            // 
            label1.Location = new Point(15, 18);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 7;
            label1.Text = "Employee";
            // 
            // label2
            // 
            label2.Location = new Point(15, 54);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 8;
            label2.Text = "From Date";
            // 
            // label3
            // 
            label3.Location = new Point(328, 54);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 9;
            label3.Text = "To Date";
            // 
            // lblSummary
            // 
            lblSummary.Location = new Point(15, 430);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(760, 20);
            lblSummary.TabIndex = 10;
            // 
            // AttendanceReportForm
            // 
            ClientSize = new Size(800, 460);
            Controls.Add(cmbUsers);
            Controls.Add(dtpFrom);
            Controls.Add(dtpTo);
            Controls.Add(btnSearch);
            Controls.Add(btnExportExcel);
            Controls.Add(chkAbsentOnly);
            Controls.Add(dgvReport);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(lblSummary);
            Name = "AttendanceReportForm";
            Text = "Attendance Report";
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }
    }
}
