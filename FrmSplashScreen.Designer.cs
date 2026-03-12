namespace Taxi
{
    partial class FrmSplashScreen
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
            this.components = new System.ComponentModel.Container();
            this.timer_splash_screen = new System.Windows.Forms.Timer(this.components);
            this.progressBar1 = new ns1.BunifuProgressBar();
            this.circularProgress1 = new DevComponents.DotNetBar.Controls.CircularProgress();
            this.lbl_lock = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // timer_splash_screen
            // 
            this.timer_splash_screen.Tick += new System.EventHandler(this.timer_splash_screen_Tick);
            // 
            // progressBar1
            // 
            this.progressBar1.BackColor = System.Drawing.Color.Silver;
            this.progressBar1.BorderRadius = 5;
            this.progressBar1.Location = new System.Drawing.Point(1, 202);
            this.progressBar1.MaximumValue = 100;
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.ProgressColor = System.Drawing.Color.Teal;
            this.progressBar1.Size = new System.Drawing.Size(282, 17);
            this.progressBar1.TabIndex = 4;
            this.progressBar1.Value = 0;
            // 
            // circularProgress1
            // 
            // 
            // 
            // 
            this.circularProgress1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.circularProgress1.Location = new System.Drawing.Point(88, 78);
            this.circularProgress1.Name = "circularProgress1";
            this.circularProgress1.ProgressColor = System.Drawing.Color.LightSeaGreen;
            this.circularProgress1.ProgressText = "loadingfchhhhhhhh";
            this.circularProgress1.ProgressTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.circularProgress1.Size = new System.Drawing.Size(112, 82);
            this.circularProgress1.Style = DevComponents.DotNetBar.eDotNetBarStyle.OfficeXP;
            this.circularProgress1.TabIndex = 5;
            // 
            // lbl_lock
            // 
            this.lbl_lock.AutoSize = true;
            this.lbl_lock.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_lock.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lbl_lock.Location = new System.Drawing.Point(28, 13);
            this.lbl_lock.Name = "lbl_lock";
            this.lbl_lock.Size = new System.Drawing.Size(66, 24);
            this.lbl_lock.TabIndex = 6;
            this.lbl_lock.Text = "label1";
            this.lbl_lock.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lbl_lock.Visible = false;
            // 
            // FrmSplashScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(46)))), ((int)(((byte)(52)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Controls.Add(this.lbl_lock);
            this.Controls.Add(this.circularProgress1);
            this.Controls.Add(this.progressBar1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmSplashScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmSplashScreen";
            this.Load += new System.EventHandler(this.FrmSplashScreen_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer_splash_screen;
        private ns1.BunifuProgressBar progressBar1;
        private DevComponents.DotNetBar.Controls.CircularProgress circularProgress1;
        private System.Windows.Forms.Label lbl_lock;
    }
}