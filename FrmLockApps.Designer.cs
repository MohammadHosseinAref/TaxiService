namespace Taxi
{
    partial class FrmLockApps
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtB_username = new ns1.BunifuMetroTextbox();
            this.txtB_password = new ns1.BunifuMetroTextbox();
            this.Btn_login = new MetroFramework.Controls.MetroButton();
            this.Btn_exit = new MetroFramework.Controls.MetroButton();
            this.SuspendLayout();
            // 
            // txtB_username
            // 
            this.txtB_username.BorderColorFocused = System.Drawing.Color.Blue;
            this.txtB_username.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtB_username.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.txtB_username.BorderThickness = 3;
            this.txtB_username.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtB_username.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtB_username.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtB_username.isPassword = false;
            this.txtB_username.Location = new System.Drawing.Point(13, 13);
            this.txtB_username.Margin = new System.Windows.Forms.Padding(4);
            this.txtB_username.Name = "txtB_username";
            this.txtB_username.Size = new System.Drawing.Size(258, 51);
            this.txtB_username.TabIndex = 0;
            this.txtB_username.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // txtB_password
            // 
            this.txtB_password.BorderColorFocused = System.Drawing.Color.Blue;
            this.txtB_password.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtB_password.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.txtB_password.BorderThickness = 3;
            this.txtB_password.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtB_password.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtB_password.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtB_password.isPassword = false;
            this.txtB_password.Location = new System.Drawing.Point(13, 83);
            this.txtB_password.Margin = new System.Windows.Forms.Padding(4);
            this.txtB_password.Name = "txtB_password";
            this.txtB_password.Size = new System.Drawing.Size(258, 51);
            this.txtB_password.TabIndex = 1;
            this.txtB_password.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // Btn_login
            // 
            this.Btn_login.Location = new System.Drawing.Point(13, 168);
            this.Btn_login.Name = "Btn_login";
            this.Btn_login.Size = new System.Drawing.Size(259, 39);
            this.Btn_login.TabIndex = 2;
            this.Btn_login.Text = "ورود";
            this.Btn_login.UseSelectable = true;
            this.Btn_login.Click += new System.EventHandler(this.Btn_login_Click);
            // 
            // Btn_exit
            // 
            this.Btn_exit.Location = new System.Drawing.Point(12, 213);
            this.Btn_exit.Name = "Btn_exit";
            this.Btn_exit.Size = new System.Drawing.Size(259, 39);
            this.Btn_exit.TabIndex = 3;
            this.Btn_exit.Text = "خروج";
            this.Btn_exit.UseSelectable = true;
            this.Btn_exit.Click += new System.EventHandler(this.Btn_exit_Click);
            // 
            // FrmLockApps
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(46)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Controls.Add(this.Btn_exit);
            this.Controls.Add(this.Btn_login);
            this.Controls.Add(this.txtB_password);
            this.Controls.Add(this.txtB_username);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmLockApps";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmLockApps";
            this.Load += new System.EventHandler(this.FrmLockApps_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ns1.BunifuMetroTextbox txtB_username;
        private ns1.BunifuMetroTextbox txtB_password;
        private MetroFramework.Controls.MetroButton Btn_login;
        private MetroFramework.Controls.MetroButton Btn_exit;

    }
}