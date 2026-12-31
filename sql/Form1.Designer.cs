namespace sql
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            employeeCreationToolStripMenuItem = new ToolStripMenuItem();
            entryToolStripMenuItem = new ToolStripMenuItem();
            inOutToolStripMenuItem = new ToolStripMenuItem();
            advanceToolStripMenuItem = new ToolStripMenuItem();
            overTimeToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            finalReportToolStripMenuItem = new ToolStripMenuItem();
            paymentSheetToolStripMenuItem = new ToolStripMenuItem();
            advanceReportToolStripMenuItem = new ToolStripMenuItem();
            deepToolStripMenuItem = new ToolStripMenuItem();
            attendanceReportToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, entryToolStripMenuItem, reportsToolStripMenuItem, deepToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(9, 3, 0, 3);
            menuStrip1.Size = new Size(993, 35);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { employeeCreationToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(82, 29);
            fileToolStripMenuItem.Text = "Master";
            // 
            // employeeCreationToolStripMenuItem
            // 
            employeeCreationToolStripMenuItem.Name = "employeeCreationToolStripMenuItem";
            employeeCreationToolStripMenuItem.Size = new Size(263, 34);
            employeeCreationToolStripMenuItem.Text = "Employee Creation";
            employeeCreationToolStripMenuItem.Click += employeeCreationToolStripMenuItem_Click;
            // 
            // entryToolStripMenuItem
            // 
            entryToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { inOutToolStripMenuItem, advanceToolStripMenuItem, overTimeToolStripMenuItem });
            entryToolStripMenuItem.Name = "entryToolStripMenuItem";
            entryToolStripMenuItem.Size = new Size(68, 29);
            entryToolStripMenuItem.Text = "Entry";
            // 
            // inOutToolStripMenuItem
            // 
            inOutToolStripMenuItem.Name = "inOutToolStripMenuItem";
            inOutToolStripMenuItem.Size = new Size(190, 34);
            inOutToolStripMenuItem.Text = "In/Out";
            inOutToolStripMenuItem.Click += inOutToolStripMenuItem_Click;
            // 
            // advanceToolStripMenuItem
            // 
            advanceToolStripMenuItem.Name = "advanceToolStripMenuItem";
            advanceToolStripMenuItem.Size = new Size(190, 34);
            advanceToolStripMenuItem.Text = "Payment";
            advanceToolStripMenuItem.Click += advanceToolStripMenuItem_Click;
            // 
            // overTimeToolStripMenuItem
            // 
            overTimeToolStripMenuItem.Name = "overTimeToolStripMenuItem";
            overTimeToolStripMenuItem.Size = new Size(190, 34);
            overTimeToolStripMenuItem.Text = "OverTime";
            overTimeToolStripMenuItem.Click += overTimeToolStripMenuItem_Click;
            // 
            // reportsToolStripMenuItem
            // 
            reportsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { finalReportToolStripMenuItem, paymentSheetToolStripMenuItem, advanceReportToolStripMenuItem, attendanceReportToolStripMenuItem });
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new Size(89, 29);
            reportsToolStripMenuItem.Text = "Reports";
            // 
            // finalReportToolStripMenuItem
            // 
            finalReportToolStripMenuItem.Name = "finalReportToolStripMenuItem";
            finalReportToolStripMenuItem.Size = new Size(280, 34);
            finalReportToolStripMenuItem.Text = "Final Report";
            finalReportToolStripMenuItem.Click += finalReportToolStripMenuItem_Click;
            // 
            // paymentSheetToolStripMenuItem
            // 
            paymentSheetToolStripMenuItem.Name = "paymentSheetToolStripMenuItem";
            paymentSheetToolStripMenuItem.Size = new Size(280, 34);
            paymentSheetToolStripMenuItem.Text = "Payment Sheet";
            paymentSheetToolStripMenuItem.Click += paymentSheetToolStripMenuItem_Click;
            // 
            // advanceReportToolStripMenuItem
            // 
            advanceReportToolStripMenuItem.Name = "advanceReportToolStripMenuItem";
            advanceReportToolStripMenuItem.Size = new Size(280, 34);
            advanceReportToolStripMenuItem.Text = "User Advance Report";
            advanceReportToolStripMenuItem.Click += advanceReportToolStripMenuItem_Click;
            // 
            // deepToolStripMenuItem
            // 
            deepToolStripMenuItem.Name = "deepToolStripMenuItem";
            deepToolStripMenuItem.Size = new Size(70, 29);
            deepToolStripMenuItem.Text = "Deep";
            deepToolStripMenuItem.Click += deepToolStripMenuItem_Click;
            // 
            // attendanceReportToolStripMenuItem
            // 
            attendanceReportToolStripMenuItem.Name = "attendanceReportToolStripMenuItem";
            attendanceReportToolStripMenuItem.Size = new Size(280, 34);
            attendanceReportToolStripMenuItem.Text = "Attendance Report";
            attendanceReportToolStripMenuItem.Click += attendanceReportToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(993, 573);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Main Window";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem employeeCreationToolStripMenuItem;
        private ToolStripMenuItem entryToolStripMenuItem;
        private ToolStripMenuItem inOutToolStripMenuItem;
        private ToolStripMenuItem advanceToolStripMenuItem;
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem finalReportToolStripMenuItem;
        private ToolStripMenuItem overTimeToolStripMenuItem;
        private ToolStripMenuItem paymentSheetToolStripMenuItem;
        private ToolStripMenuItem deepToolStripMenuItem;
        private ToolStripMenuItem advanceReportToolStripMenuItem;
        private ToolStripMenuItem attendanceReportToolStripMenuItem;
    }
}
