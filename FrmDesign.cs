using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taxi
{
    public partial class FrmDesign : Form
    {
        public FrmDesign()
        {
            InitializeComponent();
        }
        public FrmDesign(String id)
        {
            this.FormId = id;
            InitializeComponent();
        }

        public string FormId = string.Empty;
        // this groups code for desing menue
        private void btn_minimaize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void btn_exit_Click_1(object sender, EventArgs e)
        {
            if (FormId == "Frm_about_suport")
            {
                this.Close();
            }
            else
            {
                Application.Exit();
            }
        }
        private void btn_InsertPassenger_MouseMove(object sender, MouseEventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_InsertPassenger.BackColor = Color.FromArgb(36, 129, 77);
        }
        private void btn_InsertPassenger_MouseLeave(object sender, EventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_InsertPassenger.BackColor = Color.SeaGreen;
        }
        private void btn_InsertCarDriver_MouseMove(object sender, MouseEventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
            {
                btn_InsertCarDriver.BackColor = Color.FromArgb(36, 129, 77);
            }
        }
        private void btn_InsertCarDriver_MouseLeave(object sender, EventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
            {
                btn_InsertCarDriver.BackColor = Color.SeaGreen;
            }
        }
        private void btn_InsertRoad_MouseLeave(object sender, EventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_InsertRoad.BackColor = Color.SeaGreen;
        }
        private void btn_InsertRoad_MouseMove(object sender, MouseEventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_InsertRoad.BackColor = Color.FromArgb(36, 129, 77);
        }
        private void btn_InsertRequestService_MouseMove(object sender, MouseEventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_InsertRequestService.BackColor = Color.FromArgb(36, 129, 77);
        }
        private void btn_InsertRequestService_MouseLeave(object sender, EventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_InsertRequestService.BackColor = Color.SeaGreen;
        }
        private void btn_setting_MouseLeave(object sender, EventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_setting.BackColor = Color.SeaGreen;
        }
        private void btn_setting_MouseMove(object sender, MouseEventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_setting.BackColor = Color.FromArgb(36, 129, 77);
        }
        private void btn_about_MouseMove(object sender, MouseEventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_about.BackColor = Color.FromArgb(36, 129, 77);
        }
        private void btn_about_MouseLeave(object sender, EventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_about.BackColor = Color.SeaGreen;
        }
        private void btn_support_MouseLeave(object sender, EventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_support.BackColor = Color.SeaGreen;
        }
        private void btn_support_MouseMove(object sender, MouseEventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_support.BackColor = Color.FromArgb(36, 129, 77);
        }
        private void btn_fullApps_MouseLeave(object sender, EventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_fullApps.BackColor = Color.SeaGreen;
        }
        private void btn_fullApps_MouseMove(object sender, MouseEventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_fullApps.BackColor = Color.FromArgb(36, 129, 77);
        }
        private void btn_exit2_MouseLeave(object sender, EventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_exit2.BackColor = Color.SeaGreen;
        }
        private void btn_exit2_MouseMove(object sender, MouseEventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_exit2.BackColor = Color.FromArgb(36, 129, 77);
        }
        private void btn_InsertCar_MouseMove(object sender, MouseEventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_InsertCar.BackColor = Color.FromArgb(36, 129, 77);
        }
        private void btn_InsertCar_MouseLeave(object sender, EventArgs e)
        {
            if (Panel_Menue.Size.Width > 100)
                btn_InsertCar.BackColor = Color.SeaGreen;

        }
        private void btn_menue_Click(object sender, EventArgs e)
        {
            if (Panel_Menue.Size.Width == 173)
            {
                Panel_Menue.Width = 50;
                pic_Menue.Visible = false;
                btn_menue.Location = new Point(0, 0);

                btn_InsertCar.BackColor = Color.Transparent;
                btn_InsertCarDriver.BackColor = Color.Transparent;
                btn_InsertPassenger.BackColor = Color.Transparent;
                btn_InsertRequestService.BackColor = Color.Transparent;
                btn_InsertRoad.BackColor = Color.Transparent;
                btn_setting.BackColor = Color.Transparent;
                btn_support.BackColor = Color.Transparent;
                btn_about.BackColor = Color.Transparent;
                btn_exit2.BackColor = Color.Transparent;
                btn_fullApps.BackColor = Color.Transparent;

            }
            else
            {
                Panel_Menue.Width = 173;
                pic_Menue.Visible = true;
                btn_menue.Location = new Point(133, 0);

                btn_InsertCar.BackColor = Color.SeaGreen;
                btn_InsertCarDriver.BackColor = Color.SeaGreen;
                btn_InsertPassenger.BackColor = Color.SeaGreen;
                btn_InsertRequestService.BackColor = Color.SeaGreen;
                btn_InsertRoad.BackColor = Color.SeaGreen;
                btn_setting.BackColor = Color.SeaGreen;
                btn_support.BackColor = Color.SeaGreen;
                btn_about.BackColor = Color.SeaGreen;
                btn_exit2.BackColor = Color.SeaGreen;
                btn_fullApps.BackColor = Color.SeaGreen;

            }
        }

        private void btn_InsertCar_Click(object sender, EventArgs e)
        {
            this.Close();
            Frm_InsertCarDriver fr = new Frm_InsertCarDriver();
            fr.Show();

        }

        private void setColor()
        {
            try
            {

                var colorneme = "";
                try
                {

                    colorneme = db.Tbl_setting.Where(u => u.ID == 2).Select(u => u.colorname).Single();
                    String c = colorneme.ToString();

                    String t = c.Substring(0, 2);

                    String t2 = c.Substring(3, 5);
                    String t3 = t2.Replace(',', ' ');

                    String t4 = c.Substring(4, 6);
                    String t5 = t4.Replace("46,", " ");


                    int red = int.Parse(t);
                    int green = int.Parse(t3);
                    int blue = int.Parse(t5);

                    this.BackColor = Color.FromArgb(red, green, blue);
                    //String col = "#" + colorneme.ToString();
                    //this.BackColor = System.Drawing.ColorTranslator.FromHtml(col);
                    //Color.FromName( colorneme.ToString() );

                }
                catch (Exception)
                {
                    this.BackColor = Color.FromName(colorneme.ToString());
                }
            }
            catch (Exception)
            {
                this.BackColor = Color.Blue;
            }
        }
        Model.DB_taxiEntities2 db = new Model.DB_taxiEntities2();
        private void FrmDesign_Load(object sender, EventArgs e)
        {


            if (FormId == "Frm_InsertCarDriver")
            {
                panel1.Visible = false;
                btn_InsertCar.Enabled = false;
                setColor();
            }
            else if (FormId == "Frm_InsertDriver")
            {
                panel1.Visible = false;
                btn_InsertCarDriver.Enabled = false;
                setColor();
            }
            else if (FormId == "Frm_InsertPassenger")
            {
                panel1.Visible = false;
                btn_InsertPassenger.Enabled = false;
                setColor();
            }
            else if (FormId == "Frm_InsertDirection")
            {
                panel1.Visible = false;
                btn_InsertRoad.Enabled = false;
                setColor();
            }
            else if (FormId == "FrmInsertRequestService")
            {
                panel1.Visible = false;
                btn_InsertRequestService.Enabled = false;
                btn_exit.Location = new Point(1243, 0);
                setColor();
            }
            else if(FormId == "Frm_Setting")
            {
                panel1.Visible = false;
                btn_setting.Enabled = false;
                setColor();
            }
            else if(FormId=="Frm_about_suport")
            {
                panel1.Visible = false;
                this.Size = new Size(504, 319);
                Panel_Menue.Visible = false;
                btn_exit.Location = new Point(460, 0);

                //Button btnsendemail = new Button();
                
                //btnsendemail.Size = new Size(488, 49);
                //btnsendemail.Location = new Point(4, 259);
                //btnsendemail.BackColor = Color.FromArgb(7, 96, 12);
                //btnsendemail.Font = new Font("Times New Roman", 20);
                //btnsendemail.Text = "ارسال ایمیل";
                //btnsendemail.Name="btn_send_email";

                //this.Controls.Add(btnsendemail);

                //btnsendemail.Click += new System.EventHandler(this.btn_email_click);

                setColor();
            }
        }

        private void btn_email_click(object sender , EventArgs e)
        {
            Button btn = (sender as Button);

            Frm_Send_Email f = new Frm_Send_Email();
            f.ShowDialog();
//            MessageBox.Show(btn.Name + "click");
        }
        private void btn_InsertCarDriver_Click(object sender, EventArgs e)
        {
            this.Close();
            Frm_InsertDriver fd = new Frm_InsertDriver();
            fd.Show();

        }

        private void ImgB_InsertCar_Click(object sender, EventArgs e)
        {
            btn_InsertCar_Click(null, null);
        }

        private void ImgB_InsertCarDriver_Click(object sender, EventArgs e)
        {
            btn_InsertCarDriver_Click(null, null);
        }

        private void btn_InsertPassenger_Click(object sender, EventArgs e)
        {
            this.Close();
            Frm_InsertPassenger fp = new Frm_InsertPassenger();
            fp.Show();
        }

        private void btn_InsertRoad_Click(object sender, EventArgs e)
        {
            this.Close();
            Frm_Direction f = new Frm_Direction();
            f.Show();
        }

        private void lbl_InsertCar_Click(object sender, EventArgs e)
        {
            btn_InsertCar_Click(null, null);
        }

        private void lbl_InsertCarDriver_Click(object sender, EventArgs e)
        {
            this.Close();
            Frm_InsertPassenger fp = new Frm_InsertPassenger();
            fp.Show();
        }

        private void lbl_InsertPassenger_Click(object sender, EventArgs e)
        {
            lbl_InsertCarDriver_Click(null, null);
        }

        private void ImgB_InsertRequestService_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmInsertRequestService f = new FrmInsertRequestService();
            f.Show();

        }

        private void btn_setting_Click(object sender, EventArgs e)
        {
            this.Close();
            Frm_Setting f = new Frm_Setting();
            f.Show();
        }

        private void heder_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_about_Click(object sender, EventArgs e)
        {
            Frm_about_suport f = new Frm_about_suport();
            f.labelsettext.Text = " این برنامه برای تاکسی تلفنی ها نوشته شده است" + "\n" + " به کمک این برنامه" + "\n" + " میتوانید مدیرییت بهتری به تاکسی" + "\n" + " تلفنی های خود داشته باشید" + "\n" + "برنامه نویس : محمد حسین عارف" + "\n" + " mohammadhoseinaref.com";
            f.ShowDialog();
            
        }

        private void btn_support_Click(object sender, EventArgs e)
        {
            Frm_about_suport f = new Frm_about_suport();
            f.labelsettext.Text = "هر گونه سوالی یا مشکلی در زمینه این برنامه " + "\n" + " داشتین میتوانید به ایمیل زیر با بنده" + "\n" + " در ارتباط باشید " + "\n" + "\n" + " mohammad.aref2011@yahoo.com";
            f.ShowDialog();
        }

        private void btn_fullApps_Click(object sender, EventArgs e)
        {
            Frm_about_suport f = new Frm_about_suport();
            f.labelsettext.Text = " برای تهیه نسخه اصلی برنامه به " + "\n" + "ایمیل زیر پیام یدهید " + "\n" + " mohammad.aref2011@yahoo.com" + "\n" + " mohammadhoseinaref.com";
            f.ShowDialog();
        }

        private void btn_exit2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lbl_about_Click(object sender, EventArgs e)
        {
            btn_about_Click(null, null);
        }

        private void lbl_support_Click(object sender, EventArgs e)
        {
            btn_support_Click(null, null);
        }

        private void lbl_fullApps_Click(object sender, EventArgs e)
        {
            btn_fullApps_Click(null, null);
        }

        private void lbl_exit2_Click(object sender, EventArgs e)
        {
            btn_exit2_Click(null, null);
        }

        private void ImgB_setting_Click(object sender, EventArgs e)
        {
            this.Close();
            Frm_Setting f = new Frm_Setting();
            f.Show();
        }

        private void ImgB_about_Click(object sender, EventArgs e)
        {
            Frm_about_suport f = new Frm_about_suport();
            f.labelsettext.Text = " این برنامه برای تاکسی تلفنی ها نوشته شده است" + "\n" + " به کمک این برنامه" + "\n" + " میتوانید مدیرییت بهتری به تاکسی" + "\n" + " تلفنی های خود داشته باشید" + "\n" + "برنامه نویس : محمد حسین عارف" + "\n" + " mohammadhoseinaref.com";
            f.ShowDialog();
        }

        private void ImgB_support_Click(object sender, EventArgs e)
        {
            Frm_about_suport f = new Frm_about_suport();
            f.labelsettext.Text = "هر گونه سوالی یا مشکلی در زمینه این برنامه " + "\n" + " داشتین میتوانید به ایمیل زیر با بنده" + "\n" + " در ارتباط باشید " + "\n" + "\n" + " mohammad.aref2011@yahoo.com";
            f.ShowDialog();
        }

        private void ImgB_fullApps_Click(object sender, EventArgs e)
        {
            Frm_about_suport f = new Frm_about_suport();
            f.labelsettext.Text = " برای تهیه نسخه اصلی برنامه به " + "\n" + "ایمیل زیر پیام یدهید " + "\n" + " mohammad.aref2011@yahoo.com" + "\n" + " mohammadhoseinaref.com";
            f.ShowDialog();
        }

        private void ImgB_exit2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



    }

}
