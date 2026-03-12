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
    public partial class FrmLockApps : Form
    {
        public FrmLockApps()
        {
            InitializeComponent();
        }

        private void Btn_login_Click(object sender, EventArgs e)
        {
            Model.DB_taxiEntities2 db = new Model.DB_taxiEntities2();
            var username = db.Tbl_setting.Where(o => o.ID == 2).Select(u => u.username).Single();
            var password = db.Tbl_setting.Where(o => o.ID == 2).Select(u => u.pass).Single();

            if(txtB_username.Text==username && txtB_password.Text==password)
            {
                this.Close();
                Frm_Setting fd = new Frm_Setting();
                fd.Show();
            }
            else
            {
                MessageBox.Show("رمز عبور اشتباست");
            }
        }

        private void Btn_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmLockApps_Load(object sender, EventArgs e)
        {
            FrmSplashScreen fr = new FrmSplashScreen();
            fr.setcolor(this);
        }
    }
}
