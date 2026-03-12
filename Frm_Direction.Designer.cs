namespace Taxi
{
    partial class Frm_Direction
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
            this.Txtb_city = new ns1.BunifuMaterialTextbox();
            this.label11 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.Txtb_direction = new ns1.BunifuMaterialTextbox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_search = new MetroFramework.Controls.MetroButton();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Txtb_city
            // 
            this.Txtb_city.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Txtb_city.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.Txtb_city.ForeColor = System.Drawing.Color.White;
            this.Txtb_city.HintForeColor = System.Drawing.Color.Empty;
            this.Txtb_city.HintText = "";
            this.Txtb_city.isPassword = false;
            this.Txtb_city.LineFocusedColor = System.Drawing.Color.Blue;
            this.Txtb_city.LineIdleColor = System.Drawing.Color.Gray;
            this.Txtb_city.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.Txtb_city.LineThickness = 2;
            this.Txtb_city.Location = new System.Drawing.Point(872, 38);
            this.Txtb_city.Margin = new System.Windows.Forms.Padding(4);
            this.Txtb_city.Name = "Txtb_city";
            this.Txtb_city.Size = new System.Drawing.Size(250, 51);
            this.Txtb_city.TabIndex = 27;
            this.Txtb_city.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(1162, 59);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(27, 13);
            this.label11.TabIndex = 26;
            this.label11.Text = "شهر";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.webBrowser1);
            this.panel1.Location = new System.Drawing.Point(225, 104);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(988, 589);
            this.panel1.TabIndex = 28;
            // 
            // webBrowser1
            // 
            this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowser1.Location = new System.Drawing.Point(0, 0);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(988, 589);
            this.webBrowser1.TabIndex = 0;
            // 
            // Txtb_direction
            // 
            this.Txtb_direction.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Txtb_direction.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.Txtb_direction.ForeColor = System.Drawing.Color.White;
            this.Txtb_direction.HintForeColor = System.Drawing.Color.Empty;
            this.Txtb_direction.HintText = "";
            this.Txtb_direction.isPassword = false;
            this.Txtb_direction.LineFocusedColor = System.Drawing.Color.Blue;
            this.Txtb_direction.LineIdleColor = System.Drawing.Color.Gray;
            this.Txtb_direction.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.Txtb_direction.LineThickness = 2;
            this.Txtb_direction.Location = new System.Drawing.Point(481, 38);
            this.Txtb_direction.Margin = new System.Windows.Forms.Padding(4);
            this.Txtb_direction.Name = "Txtb_direction";
            this.Txtb_direction.Size = new System.Drawing.Size(280, 51);
            this.Txtb_direction.TabIndex = 30;
            this.Txtb_direction.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(801, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 29;
            this.label1.Text = "نام مسیر";
            // 
            // btn_search
            // 
            this.btn_search.Location = new System.Drawing.Point(225, 50);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(170, 48);
            this.btn_search.TabIndex = 31;
            this.btn_search.Text = "جستجو";
            this.btn_search.UseSelectable = true;
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click);
            // 
            // Frm_Direction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 730);
            this.Controls.Add(this.btn_search);
            this.Controls.Add(this.Txtb_direction);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Txtb_city);
            this.Controls.Add(this.label11);
            this.Name = "Frm_Direction";
            this.Text = "Frm_InsertDirection";
            this.Controls.SetChildIndex(this.label11, 0);
            this.Controls.SetChildIndex(this.Txtb_city, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.Txtb_direction, 0);
            this.Controls.SetChildIndex(this.btn_search, 0);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ns1.BunifuMaterialTextbox Txtb_city;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.WebBrowser webBrowser1;
        private ns1.BunifuMaterialTextbox Txtb_direction;
        private System.Windows.Forms.Label label1;
        private MetroFramework.Controls.MetroButton btn_search;
    }
}