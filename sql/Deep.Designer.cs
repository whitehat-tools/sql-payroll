using System;
using System.Drawing;
using System.Windows.Forms;

namespace sql
{
    partial class AdminResetForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnReset;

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
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnReset = new Button();
            SuspendLayout();
            // 
            // lblPassword
            // 
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(30, 19);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(200, 23);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Enter Admin Password:";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(30, 45);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(320, 25);
            txtPassword.TabIndex = 2;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.DarkRed;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(30, 86);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(320, 40);
            btnReset.TabIndex = 3;
            btnReset.Text = "Upgrade";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // AdminResetForm
            // 
            ClientSize = new Size(373, 155);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnReset);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AdminResetForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Admin Master Reset";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
