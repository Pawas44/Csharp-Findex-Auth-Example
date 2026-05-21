namespace Findexauthc_exaple
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblKeyTag = new System.Windows.Forms.Label();
            this.txtLicenseKey = new System.Windows.Forms.TextBox();
            this.lblUserTag = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassTag = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnBackToLogin = new System.Windows.Forms.Button();
            this.panelHeaderBg = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelHeaderBg.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblHeading.Location = new System.Drawing.Point(85, 45);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(283, 32);
            this.lblHeading.TabIndex = 9;
            this.lblHeading.Text = "FINDEXAUTH REGISTER";
            // 
            // lblKeyTag
            // 
            this.lblKeyTag.AutoSize = true;
            this.lblKeyTag.ForeColor = System.Drawing.Color.DarkGray;
            this.lblKeyTag.Location = new System.Drawing.Point(50, 95);
            this.lblKeyTag.Name = "lblKeyTag";
            this.lblKeyTag.Size = new System.Drawing.Size(65, 13);
            this.lblKeyTag.TabIndex = 8;
            this.lblKeyTag.Text = "License Key";
            // 
            // txtLicenseKey
            // 
            this.txtLicenseKey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(32)))));
            this.txtLicenseKey.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLicenseKey.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtLicenseKey.ForeColor = System.Drawing.Color.White;
            this.txtLicenseKey.Location = new System.Drawing.Point(50, 115);
            this.txtLicenseKey.Name = "txtLicenseKey";
            this.txtLicenseKey.Size = new System.Drawing.Size(300, 27);
            this.txtLicenseKey.TabIndex = 7;
            // 
            // lblUserTag
            // 
            this.lblUserTag.AutoSize = true;
            this.lblUserTag.ForeColor = System.Drawing.Color.DarkGray;
            this.lblUserTag.Location = new System.Drawing.Point(50, 155);
            this.lblUserTag.Name = "lblUserTag";
            this.lblUserTag.Size = new System.Drawing.Size(94, 13);
            this.lblUserTag.TabIndex = 6;
            this.lblUserTag.Text = "Desired Username";
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(32)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.Location = new System.Drawing.Point(50, 175);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(300, 27);
            this.txtUsername.TabIndex = 5;
            // 
            // lblPassTag
            // 
            this.lblPassTag.AutoSize = true;
            this.lblPassTag.ForeColor = System.Drawing.Color.DarkGray;
            this.lblPassTag.Location = new System.Drawing.Point(50, 215);
            this.lblPassTag.Name = "lblPassTag";
            this.lblPassTag.Size = new System.Drawing.Size(92, 13);
            this.lblPassTag.TabIndex = 4;
            this.lblPassTag.Text = "Desired Password";
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(32)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.Location = new System.Drawing.Point(50, 235);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '•';
            this.txtPassword.Size = new System.Drawing.Size(300, 27);
            this.txtPassword.TabIndex = 3;
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(50, 285);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(300, 35);
            this.btnRegister.TabIndex = 2;
            this.btnRegister.Text = "REGISTER";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click_1);
            // 
            // btnBackToLogin
            // 
            this.btnBackToLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(22)))));
            this.btnBackToLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToLogin.ForeColor = System.Drawing.Color.Silver;
            this.btnBackToLogin.Location = new System.Drawing.Point(50, 335);
            this.btnBackToLogin.Name = "btnBackToLogin";
            this.btnBackToLogin.Size = new System.Drawing.Size(300, 35);
            this.btnBackToLogin.TabIndex = 1;
            this.btnBackToLogin.Text = "Back to Login";
            this.btnBackToLogin.UseVisualStyleBackColor = false;
            this.btnBackToLogin.Click += new System.EventHandler(this.btnBackToLogin_Click_1);
            // 
            // panelHeaderBg
            // 
            this.panelHeaderBg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(18)))));
            this.panelHeaderBg.Controls.Add(this.btnClose);
            this.panelHeaderBg.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeaderBg.Location = new System.Drawing.Point(0, 0);
            this.panelHeaderBg.Name = "panelHeaderBg";
            this.panelHeaderBg.Size = new System.Drawing.Size(400, 30);
            this.panelHeaderBg.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.Gray;
            this.btnClose.Location = new System.Drawing.Point(365, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(35, 30);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "X";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(400, 400);
            this.Controls.Add(this.panelHeaderBg);
            this.Controls.Add(this.btnBackToLogin);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassTag);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUserTag);
            this.Controls.Add(this.txtLicenseKey);
            this.Controls.Add(this.lblKeyTag);
            this.Controls.Add(this.lblHeading);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form2_Load_2);
            this.panelHeaderBg.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblKeyTag;
        private System.Windows.Forms.TextBox txtLicenseKey;
        private System.Windows.Forms.Label lblUserTag;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassTag;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnBackToLogin;
        private System.Windows.Forms.Panel panelHeaderBg;
        private System.Windows.Forms.Button btnClose;
    }
}