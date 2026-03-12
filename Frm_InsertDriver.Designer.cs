namespace Taxi
{
    partial class Frm_InsertDriver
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label13 = new System.Windows.Forms.Label();
            this.TxtB_nationalCode = new ns1.BunifuMaterialTextbox();
            this.TxtB_name = new ns1.BunifuMaterialTextbox();
            this.label12 = new System.Windows.Forms.Label();
            this.TxtB_family = new ns1.BunifuMaterialTextbox();
            this.label11 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.TxtB_address = new ns1.BunifuMaterialTextbox();
            this.label15 = new System.Windows.Forms.Label();
            this.TxtB_tell = new ns1.BunifuMaterialTextbox();
            this.btn_saveDriver = new MetroFramework.Controls.MetroButton();
            this.label1 = new System.Windows.Forms.Label();
            this.dgv = new ns1.BunifuCustomDataGrid();
            this.btn_delete = new MetroFramework.Controls.MetroButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(1166, 212);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(57, 13);
            this.label13.TabIndex = 17;
            this.label13.Text = "شماره ملی";
            // 
            // TxtB_nationalCode
            // 
            this.TxtB_nationalCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TxtB_nationalCode.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.TxtB_nationalCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TxtB_nationalCode.HintForeColor = System.Drawing.Color.Empty;
            this.TxtB_nationalCode.HintText = "";
            this.TxtB_nationalCode.isPassword = false;
            this.TxtB_nationalCode.LineFocusedColor = System.Drawing.Color.Blue;
            this.TxtB_nationalCode.LineIdleColor = System.Drawing.Color.Gray;
            this.TxtB_nationalCode.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.TxtB_nationalCode.LineThickness = 3;
            this.TxtB_nationalCode.Location = new System.Drawing.Point(793, 192);
            this.TxtB_nationalCode.Margin = new System.Windows.Forms.Padding(4);
            this.TxtB_nationalCode.Name = "TxtB_nationalCode";
            this.TxtB_nationalCode.Size = new System.Drawing.Size(370, 33);
            this.TxtB_nationalCode.TabIndex = 16;
            this.TxtB_nationalCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtB_nationalCode.SizeChanged += new System.EventHandler(this.TxtB_nationalCode_SizeChanged);
            this.TxtB_nationalCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtB_nationalCode_KeyPress);
            // 
            // TxtB_name
            // 
            this.TxtB_name.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TxtB_name.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.TxtB_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TxtB_name.HintForeColor = System.Drawing.Color.Empty;
            this.TxtB_name.HintText = "";
            this.TxtB_name.isPassword = false;
            this.TxtB_name.LineFocusedColor = System.Drawing.Color.Blue;
            this.TxtB_name.LineIdleColor = System.Drawing.Color.Gray;
            this.TxtB_name.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.TxtB_name.LineThickness = 3;
            this.TxtB_name.Location = new System.Drawing.Point(793, 82);
            this.TxtB_name.Margin = new System.Windows.Forms.Padding(4);
            this.TxtB_name.Name = "TxtB_name";
            this.TxtB_name.Size = new System.Drawing.Size(370, 33);
            this.TxtB_name.TabIndex = 15;
            this.TxtB_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtB_name.OnValueChanged += new System.EventHandler(this.TxtB_name_OnValueChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(686, 104);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(69, 13);
            this.label12.TabIndex = 14;
            this.label12.Text = "نام خانوادگی";
            // 
            // TxtB_family
            // 
            this.TxtB_family.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TxtB_family.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.TxtB_family.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TxtB_family.HintForeColor = System.Drawing.Color.Empty;
            this.TxtB_family.HintText = "";
            this.TxtB_family.isPassword = false;
            this.TxtB_family.LineFocusedColor = System.Drawing.Color.Blue;
            this.TxtB_family.LineIdleColor = System.Drawing.Color.Gray;
            this.TxtB_family.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.TxtB_family.LineThickness = 3;
            this.TxtB_family.Location = new System.Drawing.Point(276, 83);
            this.TxtB_family.Margin = new System.Windows.Forms.Padding(4);
            this.TxtB_family.Name = "TxtB_family";
            this.TxtB_family.Size = new System.Drawing.Size(370, 33);
            this.TxtB_family.TabIndex = 13;
            this.TxtB_family.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(1203, 103);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(20, 13);
            this.label11.TabIndex = 12;
            this.label11.Text = "نام";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(725, 212);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(30, 13);
            this.label14.TabIndex = 19;
            this.label14.Text = "آدرس";
            // 
            // TxtB_address
            // 
            this.TxtB_address.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TxtB_address.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.TxtB_address.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TxtB_address.HintForeColor = System.Drawing.Color.Empty;
            this.TxtB_address.HintText = "";
            this.TxtB_address.isPassword = false;
            this.TxtB_address.LineFocusedColor = System.Drawing.Color.Blue;
            this.TxtB_address.LineIdleColor = System.Drawing.Color.Gray;
            this.TxtB_address.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.TxtB_address.LineThickness = 3;
            this.TxtB_address.Location = new System.Drawing.Point(276, 192);
            this.TxtB_address.Margin = new System.Windows.Forms.Padding(4);
            this.TxtB_address.Name = "TxtB_address";
            this.TxtB_address.Size = new System.Drawing.Size(370, 33);
            this.TxtB_address.TabIndex = 18;
            this.TxtB_address.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.White;
            this.label15.Location = new System.Drawing.Point(1166, 343);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(61, 13);
            this.label15.TabIndex = 21;
            this.label15.Text = "شماره تماس";
            // 
            // TxtB_tell
            // 
            this.TxtB_tell.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TxtB_tell.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.TxtB_tell.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TxtB_tell.HintForeColor = System.Drawing.Color.Empty;
            this.TxtB_tell.HintText = "";
            this.TxtB_tell.isPassword = false;
            this.TxtB_tell.LineFocusedColor = System.Drawing.Color.Blue;
            this.TxtB_tell.LineIdleColor = System.Drawing.Color.Gray;
            this.TxtB_tell.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.TxtB_tell.LineThickness = 3;
            this.TxtB_tell.Location = new System.Drawing.Point(793, 323);
            this.TxtB_tell.Margin = new System.Windows.Forms.Padding(4);
            this.TxtB_tell.Name = "TxtB_tell";
            this.TxtB_tell.Size = new System.Drawing.Size(370, 33);
            this.TxtB_tell.TabIndex = 20;
            this.TxtB_tell.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btn_saveDriver
            // 
            this.btn_saveDriver.FontWeight = MetroFramework.MetroButtonWeight.Light;
            this.btn_saveDriver.Location = new System.Drawing.Point(565, 415);
            this.btn_saveDriver.Name = "btn_saveDriver";
            this.btn_saveDriver.Size = new System.Drawing.Size(259, 63);
            this.btn_saveDriver.Style = MetroFramework.MetroColorStyle.Blue;
            this.btn_saveDriver.TabIndex = 22;
            this.btn_saveDriver.Text = "ثبت";
            this.btn_saveDriver.UseSelectable = true;
            this.btn_saveDriver.Click += new System.EventHandler(this.btn_saveDriver_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(1013, 229);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 13);
            this.label1.TabIndex = 23;
            this.label1.Text = "تعداد کاراکتر ها باید 10 تا باشد";
            // 
            // dgv
            // 
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.SeaGreen;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.SeaGreen;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.DoubleBuffered = true;
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.HeaderBgColor = System.Drawing.Color.SeaGreen;
            this.dgv.HeaderForeColor = System.Drawing.Color.SeaGreen;
            this.dgv.Location = new System.Drawing.Point(276, 498);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv.Size = new System.Drawing.Size(919, 150);
            this.dgv.TabIndex = 24;
            // 
            // btn_delete
            // 
            this.btn_delete.FontWeight = MetroFramework.MetroButtonWeight.Light;
            this.btn_delete.Location = new System.Drawing.Point(565, 661);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(259, 63);
            this.btn_delete.Style = MetroFramework.MetroColorStyle.Blue;
            this.btn_delete.TabIndex = 25;
            this.btn_delete.Text = "حذف";
            this.btn_delete.UseSelectable = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // Frm_InsertDriver
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 730);
            this.Controls.Add(this.btn_delete);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_saveDriver);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.TxtB_tell);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.TxtB_address);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.TxtB_nationalCode);
            this.Controls.Add(this.TxtB_name);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.TxtB_family);
            this.Controls.Add(this.label11);
            this.Name = "Frm_InsertDriver";
            this.Text = "Frm_InsertDriver";
            this.Load += new System.EventHandler(this.Frm_InsertDriver_Load);
            this.Controls.SetChildIndex(this.label11, 0);
            this.Controls.SetChildIndex(this.TxtB_family, 0);
            this.Controls.SetChildIndex(this.label12, 0);
            this.Controls.SetChildIndex(this.TxtB_name, 0);
            this.Controls.SetChildIndex(this.TxtB_nationalCode, 0);
            this.Controls.SetChildIndex(this.label13, 0);
            this.Controls.SetChildIndex(this.TxtB_address, 0);
            this.Controls.SetChildIndex(this.label14, 0);
            this.Controls.SetChildIndex(this.TxtB_tell, 0);
            this.Controls.SetChildIndex(this.label15, 0);
            this.Controls.SetChildIndex(this.btn_saveDriver, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.dgv, 0);
            this.Controls.SetChildIndex(this.btn_delete, 0);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label13;
        private ns1.BunifuMaterialTextbox TxtB_nationalCode;
        private ns1.BunifuMaterialTextbox TxtB_name;
        private System.Windows.Forms.Label label12;
        private ns1.BunifuMaterialTextbox TxtB_family;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label14;
        private ns1.BunifuMaterialTextbox TxtB_address;
        private System.Windows.Forms.Label label15;
        private ns1.BunifuMaterialTextbox TxtB_tell;
        private MetroFramework.Controls.MetroButton btn_saveDriver;
        private System.Windows.Forms.Label label1;
        private ns1.BunifuCustomDataGrid dgv;
        private MetroFramework.Controls.MetroButton btn_delete;

    }
}