namespace Taxi
{
    partial class Frm_InsertCarDriver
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.Txtb_PlakCar = new ns1.BunifuMaterialTextbox();
            this.TxtB_nameCar = new ns1.BunifuMaterialTextbox();
            this.ComB_NameDriver = new MetroFramework.Controls.MetroComboBox();
            this.lbl_nameDriver = new System.Windows.Forms.Label();
            this.panel_setNameDriver = new System.Windows.Forms.Panel();
            this.btn_saveCar = new MetroFramework.Controls.MetroButton();
            this.ComB_ownership = new MetroFramework.Controls.MetroComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_deleteCar = new MetroFramework.Controls.MetroButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lbl_name_choose = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lbl_title = new System.Windows.Forms.Label();
            this.ComB_choose = new MetroFramework.Controls.MetroComboBox();
            this.RB_drivere = new MaterialSkin.Controls.MaterialRadioButton();
            this.RB_Car = new MaterialSkin.Controls.MaterialRadioButton();
            this.dgv = new ns1.BunifuCustomDataGrid();
            this.panel_setNameDriver.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(1165, 124);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(52, 13);
            this.label11.TabIndex = 6;
            this.label11.Text = "نام ماشین";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(678, 140);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(25, 13);
            this.label12.TabIndex = 8;
            this.label12.Text = "پلاک";
            // 
            // Txtb_PlakCar
            // 
            this.Txtb_PlakCar.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Txtb_PlakCar.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.Txtb_PlakCar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Txtb_PlakCar.HintForeColor = System.Drawing.Color.Empty;
            this.Txtb_PlakCar.HintText = "";
            this.Txtb_PlakCar.isPassword = false;
            this.Txtb_PlakCar.LineFocusedColor = System.Drawing.Color.Blue;
            this.Txtb_PlakCar.LineIdleColor = System.Drawing.Color.Gray;
            this.Txtb_PlakCar.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.Txtb_PlakCar.LineThickness = 3;
            this.Txtb_PlakCar.Location = new System.Drawing.Point(242, 125);
            this.Txtb_PlakCar.Margin = new System.Windows.Forms.Padding(4);
            this.Txtb_PlakCar.Name = "Txtb_PlakCar";
            this.Txtb_PlakCar.Size = new System.Drawing.Size(370, 33);
            this.Txtb_PlakCar.TabIndex = 1;
            this.Txtb_PlakCar.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // TxtB_nameCar
            // 
            this.TxtB_nameCar.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TxtB_nameCar.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.TxtB_nameCar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TxtB_nameCar.HintForeColor = System.Drawing.Color.Empty;
            this.TxtB_nameCar.HintText = "";
            this.TxtB_nameCar.isPassword = false;
            this.TxtB_nameCar.LineFocusedColor = System.Drawing.Color.Blue;
            this.TxtB_nameCar.LineIdleColor = System.Drawing.Color.Gray;
            this.TxtB_nameCar.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.TxtB_nameCar.LineThickness = 3;
            this.TxtB_nameCar.Location = new System.Drawing.Point(756, 113);
            this.TxtB_nameCar.Margin = new System.Windows.Forms.Padding(4);
            this.TxtB_nameCar.Name = "TxtB_nameCar";
            this.TxtB_nameCar.Size = new System.Drawing.Size(370, 33);
            this.TxtB_nameCar.TabIndex = 0;
            this.TxtB_nameCar.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // ComB_NameDriver
            // 
            this.ComB_NameDriver.FormattingEnabled = true;
            this.ComB_NameDriver.ItemHeight = 23;
            this.ComB_NameDriver.Location = new System.Drawing.Point(16, 11);
            this.ComB_NameDriver.Name = "ComB_NameDriver";
            this.ComB_NameDriver.Size = new System.Drawing.Size(187, 29);
            this.ComB_NameDriver.TabIndex = 3;
            this.ComB_NameDriver.UseSelectable = true;
            // 
            // lbl_nameDriver
            // 
            this.lbl_nameDriver.AutoSize = true;
            this.lbl_nameDriver.ForeColor = System.Drawing.Color.White;
            this.lbl_nameDriver.Location = new System.Drawing.Point(209, 20);
            this.lbl_nameDriver.Name = "lbl_nameDriver";
            this.lbl_nameDriver.Size = new System.Drawing.Size(50, 13);
            this.lbl_nameDriver.TabIndex = 14;
            this.lbl_nameDriver.Text = "نام راننده";
            // 
            // panel_setNameDriver
            // 
            this.panel_setNameDriver.Controls.Add(this.ComB_NameDriver);
            this.panel_setNameDriver.Controls.Add(this.lbl_nameDriver);
            this.panel_setNameDriver.Enabled = false;
            this.panel_setNameDriver.Location = new System.Drawing.Point(553, 265);
            this.panel_setNameDriver.Name = "panel_setNameDriver";
            this.panel_setNameDriver.Size = new System.Drawing.Size(293, 59);
            this.panel_setNameDriver.TabIndex = 15;
            // 
            // btn_saveCar
            // 
            this.btn_saveCar.FontWeight = MetroFramework.MetroButtonWeight.Light;
            this.btn_saveCar.Location = new System.Drawing.Point(553, 376);
            this.btn_saveCar.Name = "btn_saveCar";
            this.btn_saveCar.Size = new System.Drawing.Size(259, 63);
            this.btn_saveCar.Style = MetroFramework.MetroColorStyle.Blue;
            this.btn_saveCar.TabIndex = 4;
            this.btn_saveCar.Text = "ثبت";
            this.btn_saveCar.UseSelectable = true;
            this.btn_saveCar.Click += new System.EventHandler(this.btn_saveCar_Click);
            // 
            // ComB_ownership
            // 
            this.ComB_ownership.FormattingEnabled = true;
            this.ComB_ownership.ItemHeight = 23;
            this.ComB_ownership.Location = new System.Drawing.Point(569, 205);
            this.ComB_ownership.Name = "ComB_ownership";
            this.ComB_ownership.Size = new System.Drawing.Size(187, 29);
            this.ComB_ownership.TabIndex = 2;
            this.ComB_ownership.UseSelectable = true;
            this.ComB_ownership.SelectedIndexChanged += new System.EventHandler(this.ComB_ownership_SelectedIndexChanged_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(768, 210);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 16;
            this.label1.Text = "نوع مالکیت";
            // 
            // btn_deleteCar
            // 
            this.btn_deleteCar.FontWeight = MetroFramework.MetroButtonWeight.Light;
            this.btn_deleteCar.Location = new System.Drawing.Point(553, 655);
            this.btn_deleteCar.Name = "btn_deleteCar";
            this.btn_deleteCar.Size = new System.Drawing.Size(259, 63);
            this.btn_deleteCar.Style = MetroFramework.MetroColorStyle.Blue;
            this.btn_deleteCar.TabIndex = 17;
            this.btn_deleteCar.Text = "حذف";
            this.btn_deleteCar.UseSelectable = true;
            this.btn_deleteCar.Click += new System.EventHandler(this.btn_deleteCar_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lbl_name_choose);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.lbl_title);
            this.groupBox3.Controls.Add(this.ComB_choose);
            this.groupBox3.Controls.Add(this.RB_drivere);
            this.groupBox3.Controls.Add(this.RB_Car);
            this.groupBox3.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox3.Location = new System.Drawing.Point(871, 220);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox3.Size = new System.Drawing.Size(343, 207);
            this.groupBox3.TabIndex = 41;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "انتخاب راننده";
            this.groupBox3.Visible = false;
            // 
            // lbl_name_choose
            // 
            this.lbl_name_choose.AutoSize = true;
            this.lbl_name_choose.ForeColor = System.Drawing.Color.White;
            this.lbl_name_choose.Location = new System.Drawing.Point(78, 161);
            this.lbl_name_choose.Name = "lbl_name_choose";
            this.lbl_name_choose.Size = new System.Drawing.Size(19, 13);
            this.lbl_name_choose.TabIndex = 49;
            this.lbl_name_choose.Text = "....";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.White;
            this.label15.Location = new System.Drawing.Point(243, 104);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(50, 13);
            this.label15.TabIndex = 48;
            this.label15.Text = "نام راننده";
            // 
            // lbl_title
            // 
            this.lbl_title.AutoSize = true;
            this.lbl_title.ForeColor = System.Drawing.Color.White;
            this.lbl_title.Location = new System.Drawing.Point(162, 161);
            this.lbl_title.Name = "lbl_title";
            this.lbl_title.Size = new System.Drawing.Size(131, 13);
            this.lbl_title.TabIndex = 48;
            this.lbl_title.Text = "ماشین متعلق به آقا / خانم :";
            // 
            // ComB_choose
            // 
            this.ComB_choose.FormattingEnabled = true;
            this.ComB_choose.ItemHeight = 23;
            this.ComB_choose.Location = new System.Drawing.Point(47, 101);
            this.ComB_choose.Name = "ComB_choose";
            this.ComB_choose.Size = new System.Drawing.Size(162, 29);
            this.ComB_choose.TabIndex = 2;
            this.ComB_choose.UseSelectable = true;
            this.ComB_choose.SelectedIndexChanged += new System.EventHandler(this.ComB_choose_SelectedIndexChanged);
            // 
            // RB_drivere
            // 
            this.RB_drivere.AutoSize = true;
            this.RB_drivere.Depth = 0;
            this.RB_drivere.Font = new System.Drawing.Font("Roboto", 10F);
            this.RB_drivere.Location = new System.Drawing.Point(192, 40);
            this.RB_drivere.Margin = new System.Windows.Forms.Padding(0);
            this.RB_drivere.MouseLocation = new System.Drawing.Point(-1, -1);
            this.RB_drivere.MouseState = MaterialSkin.MouseState.HOVER;
            this.RB_drivere.Name = "RB_drivere";
            this.RB_drivere.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RB_drivere.Ripple = true;
            this.RB_drivere.Size = new System.Drawing.Size(92, 30);
            this.RB_drivere.TabIndex = 1;
            this.RB_drivere.TabStop = true;
            this.RB_drivere.Text = "انتخاب راننده";
            this.RB_drivere.UseVisualStyleBackColor = true;
            this.RB_drivere.CheckedChanged += new System.EventHandler(this.RB_drivere_CheckedChanged);
            // 
            // RB_Car
            // 
            this.RB_Car.AutoSize = true;
            this.RB_Car.Depth = 0;
            this.RB_Car.Font = new System.Drawing.Font("Roboto", 10F);
            this.RB_Car.Location = new System.Drawing.Point(47, 40);
            this.RB_Car.Margin = new System.Windows.Forms.Padding(0);
            this.RB_Car.MouseLocation = new System.Drawing.Point(-1, -1);
            this.RB_Car.MouseState = MaterialSkin.MouseState.HOVER;
            this.RB_Car.Name = "RB_Car";
            this.RB_Car.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RB_Car.Ripple = true;
            this.RB_Car.Size = new System.Drawing.Size(94, 30);
            this.RB_Car.TabIndex = 0;
            this.RB_Car.TabStop = true;
            this.RB_Car.Text = "انتخاب ماشین";
            this.RB_Car.UseVisualStyleBackColor = true;
            this.RB_Car.CheckedChanged += new System.EventHandler(this.RB_Car_CheckedChanged);
            // 
            // dgv
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.SeaGreen;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.SeaGreen;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.DoubleBuffered = true;
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.HeaderBgColor = System.Drawing.Color.SeaGreen;
            this.dgv.HeaderForeColor = System.Drawing.Color.SeaGreen;
            this.dgv.Location = new System.Drawing.Point(351, 493);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv.Size = new System.Drawing.Size(614, 141);
            this.dgv.TabIndex = 42;
            // 
            // Frm_InsertCarDriver
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 730);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btn_deleteCar);
            this.Controls.Add(this.ComB_ownership);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_saveCar);
            this.Controls.Add(this.panel_setNameDriver);
            this.Controls.Add(this.TxtB_nameCar);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.Txtb_PlakCar);
            this.Controls.Add(this.label11);
            this.Name = "Frm_InsertCarDriver";
            this.Text = "Frm_InsertCarDriver";
            this.Load += new System.EventHandler(this.Frm_InsertCarDriver_Load);
            this.Controls.SetChildIndex(this.label11, 0);
            this.Controls.SetChildIndex(this.Txtb_PlakCar, 0);
            this.Controls.SetChildIndex(this.label12, 0);
            this.Controls.SetChildIndex(this.TxtB_nameCar, 0);
            this.Controls.SetChildIndex(this.panel_setNameDriver, 0);
            this.Controls.SetChildIndex(this.btn_saveCar, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.ComB_ownership, 0);
            this.Controls.SetChildIndex(this.btn_deleteCar, 0);
            this.Controls.SetChildIndex(this.groupBox3, 0);
            this.Controls.SetChildIndex(this.dgv, 0);
            this.panel_setNameDriver.ResumeLayout(false);
            this.panel_setNameDriver.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private ns1.BunifuMaterialTextbox Txtb_PlakCar;
        private ns1.BunifuMaterialTextbox TxtB_nameCar;
        private MetroFramework.Controls.MetroComboBox ComB_NameDriver;
        private System.Windows.Forms.Label lbl_nameDriver;
        private System.Windows.Forms.Panel panel_setNameDriver;
        private MetroFramework.Controls.MetroButton btn_saveCar;
        private MetroFramework.Controls.MetroComboBox ComB_ownership;
        private System.Windows.Forms.Label label1;
        private MetroFramework.Controls.MetroButton btn_deleteCar;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lbl_name_choose;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lbl_title;
        private MetroFramework.Controls.MetroComboBox ComB_choose;
        private MaterialSkin.Controls.MaterialRadioButton RB_drivere;
        private MaterialSkin.Controls.MaterialRadioButton RB_Car;
        private ns1.BunifuCustomDataGrid dgv;

    }
}