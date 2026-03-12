namespace Taxi
{
    partial class Frm_about_suport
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
            this.labelsettext = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelsettext
            // 
            this.labelsettext.AutoSize = true;
            this.labelsettext.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelsettext.Location = new System.Drawing.Point(19, 63);
            this.labelsettext.Name = "labelsettext";
            this.labelsettext.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.labelsettext.Size = new System.Drawing.Size(92, 31);
            this.labelsettext.TabIndex = 5;
            this.labelsettext.Text = "label1";
            this.labelsettext.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Frm_about_suport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 319);
            this.Controls.Add(this.labelsettext);
            this.Name = "Frm_about_suport";
            this.Text = "Frm_about_suport";
            this.Controls.SetChildIndex(this.labelsettext, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label labelsettext;
    }
}