namespace Taxi
{
    partial class Frm_Send_Email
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.Txtb_Email = new ns1.BunifuMaterialTextbox();
            this.label1 = new System.Windows.Forms.Label();
            this.Txtb_Pass = new ns1.BunifuMaterialTextbox();
            this.btn_check = new MetroFramework.Controls.MetroButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Btn_sned = new MetroFramework.Controls.MetroButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Txtb_Subject = new ns1.BunifuMaterialTextbox();
            this.TxtB_text = new System.Windows.Forms.RichTextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_check);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.Txtb_Pass);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.Txtb_Email);
            this.panel1.Location = new System.Drawing.Point(179, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(470, 195);
            this.panel1.TabIndex = 4;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(405, 38);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(30, 13);
            this.label12.TabIndex = 10;
            this.label12.Text = "ایمیل";
            // 
            // Txtb_Email
            // 
            this.Txtb_Email.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Txtb_Email.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.Txtb_Email.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Txtb_Email.HintForeColor = System.Drawing.Color.Empty;
            this.Txtb_Email.HintText = "";
            this.Txtb_Email.isPassword = false;
            this.Txtb_Email.LineFocusedColor = System.Drawing.Color.Blue;
            this.Txtb_Email.LineIdleColor = System.Drawing.Color.Gray;
            this.Txtb_Email.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.Txtb_Email.LineThickness = 3;
            this.Txtb_Email.Location = new System.Drawing.Point(4, 18);
            this.Txtb_Email.Margin = new System.Windows.Forms.Padding(4);
            this.Txtb_Email.Name = "Txtb_Email";
            this.Txtb_Email.Size = new System.Drawing.Size(370, 33);
            this.Txtb_Email.TabIndex = 9;
            this.Txtb_Email.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(405, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "رمز عبور";
            // 
            // Txtb_Pass
            // 
            this.Txtb_Pass.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Txtb_Pass.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.Txtb_Pass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Txtb_Pass.HintForeColor = System.Drawing.Color.Empty;
            this.Txtb_Pass.HintText = "";
            this.Txtb_Pass.isPassword = false;
            this.Txtb_Pass.LineFocusedColor = System.Drawing.Color.Blue;
            this.Txtb_Pass.LineIdleColor = System.Drawing.Color.Gray;
            this.Txtb_Pass.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.Txtb_Pass.LineThickness = 3;
            this.Txtb_Pass.Location = new System.Drawing.Point(4, 88);
            this.Txtb_Pass.Margin = new System.Windows.Forms.Padding(4);
            this.Txtb_Pass.Name = "Txtb_Pass";
            this.Txtb_Pass.Size = new System.Drawing.Size(370, 33);
            this.Txtb_Pass.TabIndex = 11;
            this.Txtb_Pass.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btn_check
            // 
            this.btn_check.FontWeight = MetroFramework.MetroButtonWeight.Light;
            this.btn_check.Location = new System.Drawing.Point(66, 138);
            this.btn_check.Name = "btn_check";
            this.btn_check.Size = new System.Drawing.Size(259, 42);
            this.btn_check.Style = MetroFramework.MetroColorStyle.Blue;
            this.btn_check.TabIndex = 18;
            this.btn_check.Text = "بررسی";
            this.btn_check.UseSelectable = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.TxtB_text);
            this.panel2.Controls.Add(this.Btn_sned);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.Txtb_Subject);
            this.panel2.Location = new System.Drawing.Point(178, 266);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(470, 299);
            this.panel2.TabIndex = 19;
            // 
            // Btn_sned
            // 
            this.Btn_sned.FontWeight = MetroFramework.MetroButtonWeight.Light;
            this.Btn_sned.Location = new System.Drawing.Point(67, 254);
            this.Btn_sned.Name = "Btn_sned";
            this.Btn_sned.Size = new System.Drawing.Size(259, 42);
            this.Btn_sned.Style = MetroFramework.MetroColorStyle.Blue;
            this.Btn_sned.TabIndex = 18;
            this.Btn_sned.Text = "ارسال";
            this.Btn_sned.UseSelectable = true;
            this.Btn_sned.Click += new System.EventHandler(this.Btn_sned_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(405, 108);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "رمز عبور";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(405, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "موضوع";
            // 
            // Txtb_Subject
            // 
            this.Txtb_Subject.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Txtb_Subject.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.Txtb_Subject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Txtb_Subject.HintForeColor = System.Drawing.Color.Empty;
            this.Txtb_Subject.HintText = "";
            this.Txtb_Subject.isPassword = false;
            this.Txtb_Subject.LineFocusedColor = System.Drawing.Color.Blue;
            this.Txtb_Subject.LineIdleColor = System.Drawing.Color.Gray;
            this.Txtb_Subject.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.Txtb_Subject.LineThickness = 3;
            this.Txtb_Subject.Location = new System.Drawing.Point(4, 18);
            this.Txtb_Subject.Margin = new System.Windows.Forms.Padding(4);
            this.Txtb_Subject.Name = "Txtb_Subject";
            this.Txtb_Subject.Size = new System.Drawing.Size(370, 33);
            this.Txtb_Subject.TabIndex = 9;
            this.Txtb_Subject.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // TxtB_text
            // 
            this.TxtB_text.Location = new System.Drawing.Point(5, 83);
            this.TxtB_text.Name = "TxtB_text";
            this.TxtB_text.Size = new System.Drawing.Size(369, 151);
            this.TxtB_text.TabIndex = 19;
            this.TxtB_text.Text = "";
            // 
            // Frm_Send_Email
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(661, 577);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Frm_Send_Email";
            this.Text = "Frm_Send_Email";
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private ns1.BunifuMaterialTextbox Txtb_Pass;
        private System.Windows.Forms.Label label12;
        private ns1.BunifuMaterialTextbox Txtb_Email;
        private MetroFramework.Controls.MetroButton btn_check;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RichTextBox TxtB_text;
        private MetroFramework.Controls.MetroButton Btn_sned;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private ns1.BunifuMaterialTextbox Txtb_Subject;
    }
}