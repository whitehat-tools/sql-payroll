namespace sql
{
    partial class SignSheetForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnExport;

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
            btnExport = new Button();
            SuspendLayout();
            // 
            // btnExport
            // 
            btnExport.Location = new Point(20, 20);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(150, 40);
            btnExport.TabIndex = 0;
            btnExport.Text = "&Sign Sheet Form";
            btnExport.Click += btnExport_Click;
            // 
            // SignSheetForm
            // 
            ClientSize = new Size(198, 92);
            Controls.Add(btnExport);
            Name = "SignSheetForm";
            Text = "Sign Sheet Form";
            ResumeLayout(false);
        }
    }
}
