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
    public partial class FrmSplashScreen : Form
    {
        public FrmSplashScreen()
        {
            InitializeComponent();
        }
        public void setcolor(Form f)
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

                    f.BackColor = Color.FromArgb(red, green, blue);
                }
                catch (Exception)
                {
                    f.BackColor = Color.FromName(colorneme.ToString());
                }
            }
            catch (Exception)
            {
                f.BackColor = Color.Blue;
            }
        }
        private void FrmSplashScreen_Load(object sender, EventArgs e)
        {
            timer_splash_screen.Enabled = true;
            timer_splash_screen.Interval = 300;
            timer_splash_screen.Start();

            setcolor(this);

            string s = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\SOFTWARE", "TAXI", "").ToString();
            if (s != "1234")
            {
                lbl_lock.Visible = true;

                int x = Convert.ToInt32(Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\SOFTWARE", "countTAXI", "-999").ToString());
                if (x == -999)
                {
                    Microsoft.Win32.Registry.SetValue(@"HKEY_CURRENT_USER\SOFTWARE", "countTAXI", "2");
                }
                else if (x > 0)
                    Microsoft.Win32.Registry.SetValue(@"HKEY_CURRENT_USER\SOFTWARE", "countTAXI", --x);
                else
                {
                    timer_splash_screen.Stop();
                    Frm_Registery f1 = new Frm_Registery();
                    f1.ShowDialog();

                    lbl_lock.Visible = false;
                }

                lbl_lock.Text = x.ToString() + "مجاز به استفاده رایگان هستیند";
            }

        }
        Model.DB_taxiEntities2 db = new Model.DB_taxiEntities2();
        private void timer_splash_screen_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < progressBar1.Maximum_Value)
            {
                progressBar1.Value += 20;
                circularProgress1.Value += 20;
            }
            else
            {
                var set_login = db.Tbl_setting.Where(o => o.ID == 2).Select(u => u.set_login).Single();
                if (Convert.ToInt32(set_login) == 1)
                {
                    timer_splash_screen.Stop();
                    this.Hide();
                    FrmLockApps fl = new FrmLockApps();
                    fl.ShowDialog();
                }
                else
                {
                    timer_splash_screen.Stop();
                    FrmDesign fLogin = new FrmDesign();
                    fLogin.Show();

                    this.Hide();
                }
            }
        }
    }
}
