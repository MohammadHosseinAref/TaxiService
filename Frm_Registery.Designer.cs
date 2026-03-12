namespace Taxi
{
    partial class Frm_Registery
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
            this.TxtB_Code = new ns1.BunifuMetroTextbox();
            this.Btn_login = new MetroFramework.Controls.MetroButton();
            this.Btn_exit = new MetroFramework.Controls.MetroButton();
            this.SuspendLayout();
            // 
            // TxtB_Code
            // 
            this.TxtB_Code.BorderColorFocused = System.Drawing.Color.Blue;
            this.TxtB_Code.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TxtB_Code.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.TxtB_Code.BorderThickness = 3;
            this.TxtB_Code.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TxtB_Code.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.TxtB_Code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TxtB_Code.isPassword = false;
            this.TxtB_Code.Location = new System.Drawing.Point(23, 27);
            this.TxtB_Code.Margin = new System.Windows.Forms.Padding(4);
            this.TxtB_Code.Name = "TxtB_Code";
            this.TxtB_Code.Size = new System.Drawing.Size(236, 44);
            this.TxtB_Code.TabIndex = 0;
            this.TxtB_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // Btn_login
            // 
            this.Btn_login.Location = new System.Drawing.Point(23, 108);
            this.Btn_login.Name = "Btn_login";
            this.Btn_login.Size = new System.Drawing.Size(236, 23);
            this.Btn_login.TabIndex = 2;
            this.Btn_login.Text = "ورود";
            this.Btn_login.UseSelectable = true;
            this.Btn_login.Click += new System.EventHandler(this.Btn_login_Click);
            // 
            // Btn_exit
            // 
            this.Btn_exit.Location = new System.Drawing.Point(23, 147);
            this.Btn_exit.Name = "Btn_exit";
            this.Btn_exit.Size = new System.Drawing.Size(236, 23);
            this.Btn_exit.TabIndex = 3;
            this.Btn_exit.Text = "خروج";
            this.Btn_exit.UseSelectable = true;
            this.Btn_exit.Click += new System.EventHandler(this.Btn_exit_Click);
            // 
            // Frm_Registery
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(46)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(280, 207);
            this.Controls.Add(this.Btn_exit);
            this.Controls.Add(this.Btn_login);
            this.Controls.Add(this.TxtB_Code);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_Registery";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_Registery";
            this.ResumeLayout(false);

        }

        #endregion

        private ns1.BunifuMetroTextbox TxtB_Code;
        private MetroFramework.Controls.MetroButton Btn_login;
        private MetroFramework.Controls.MetroButton Btn_exit;
    }
}