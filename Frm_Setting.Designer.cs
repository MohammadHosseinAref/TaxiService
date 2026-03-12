namespace Taxi
{
    partial class Frm_Setting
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
            this.btn_next = new MaterialSkin.Controls.MaterialFlatButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_save = new MetroFramework.Controls.MetroButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtB_password = new ns1.BunifuMaterialTextbox();
            this.txtB_username = new ns1.BunifuMaterialTextbox();
            this.Btn_saveLock = new MetroFramework.Controls.MetroButton();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_next
            // 
            this.btn_next.AutoSize = true;
            this.btn_next.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_next.Depth = 0;
            this.btn_next.Location = new System.Drawing.Point(114, 22);
            this.btn_next.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_next.MouseState = MaterialSkin.MouseState.HOVER;
            this.btn_next.Name = "btn_next";
            this.btn_next.Primary = false;
            this.btn_next.Size = new System.Drawing.Size(35, 36);
            this.btn_next.TabIndex = 5;
            this.btn_next.Text = "بعدی";
            this.btn_next.UseVisualStyleBackColor = true;
            this.btn_next.Click += new System.EventHandler(this.btn_next_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_save);
            this.groupBox1.Controls.Add(this.btn_next);
            this.groupBox1.Location = new System.Drawing.Point(579, 68);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 100);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "تنظیمات رنگ";
            // 
            // btn_save
            // 
            this.btn_save.Location = new System.Drawing.Point(36, 67);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(75, 23);
            this.btn_save.TabIndex = 6;
            this.btn_save.Text = "ذخیره";
            this.btn_save.UseSelectable = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.txtB_password);
            this.groupBox2.Controls.Add(this.txtB_username);
            this.groupBox2.Controls.Add(this.Btn_saveLock);
            this.groupBox2.Location = new System.Drawing.Point(506, 212);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(369, 296);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "قفل";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label9.Location = new System.Drawing.Point(301, 137);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 13);
            this.label9.TabIndex = 10;
            this.label9.Text = "رمز عبور";
            this.label9.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label8.Location = new System.Drawing.Point(290, 33);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(58, 13);
            this.label8.TabIndex = 9;
            this.label8.Text = "نام کاربری";
            this.label8.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // txtB_password
            // 
            this.txtB_password.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtB_password.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtB_password.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtB_password.HintForeColor = System.Drawing.Color.Empty;
            this.txtB_password.HintText = "";
            this.txtB_password.isPassword = false;
            this.txtB_password.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtB_password.LineIdleColor = System.Drawing.Color.Gray;
            this.txtB_password.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtB_password.LineThickness = 3;
            this.txtB_password.Location = new System.Drawing.Point(16, 147);
            this.txtB_password.Margin = new System.Windows.Forms.Padding(4);
            this.txtB_password.Name = "txtB_password";
            this.txtB_password.Size = new System.Drawing.Size(337, 44);
            this.txtB_password.TabIndex = 8;
            this.txtB_password.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // txtB_username
            // 
            this.txtB_username.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtB_username.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtB_username.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtB_username.HintForeColor = System.Drawing.Color.Empty;
            this.txtB_username.HintText = "";
            this.txtB_username.isPassword = false;
            this.txtB_username.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtB_username.LineIdleColor = System.Drawing.Color.Gray;
            this.txtB_username.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtB_username.LineThickness = 3;
            this.txtB_username.Location = new System.Drawing.Point(16, 42);
            this.txtB_username.Margin = new System.Windows.Forms.Padding(4);
            this.txtB_username.Name = "txtB_username";
            this.txtB_username.Size = new System.Drawing.Size(337, 44);
            this.txtB_username.TabIndex = 7;
            this.txtB_username.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // Btn_saveLock
            // 
            this.Btn_saveLock.Location = new System.Drawing.Point(52, 251);
            this.Btn_saveLock.Name = "Btn_saveLock";
            this.Btn_saveLock.Size = new System.Drawing.Size(268, 23);
            this.Btn_saveLock.TabIndex = 6;
            this.Btn_saveLock.Text = "ذخیره";
            this.Btn_saveLock.UseSelectable = true;
            this.Btn_saveLock.Click += new System.EventHandler(this.Btn_saveLock_Click);
            // 
            // Frm_Setting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 730);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Frm_Setting";
            this.Text = "Frm_Setting";
            this.Load += new System.EventHandler(this.Frm_Setting_Load);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private MaterialSkin.Controls.MaterialFlatButton btn_next;
        private System.Windows.Forms.GroupBox groupBox1;
        private MetroFramework.Controls.MetroButton btn_save;
        private System.Windows.Forms.GroupBox groupBox2;
        private ns1.BunifuMaterialTextbox txtB_password;
        private ns1.BunifuMaterialTextbox txtB_username;
        private MetroFramework.Controls.MetroButton Btn_saveLock;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
    }
}