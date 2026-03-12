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
    public partial class Frm_Registery : Form
    {
        public Frm_Registery()
        {
            InitializeComponent();
        }

        private void Btn_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Btn_login_Click(object sender, EventArgs e)
        {
            if (TxtB_Code.Text == "1234")
            {
                Microsoft.Win32.Registry.SetValue(@"HKEY_CURRENT_USER\SOFTWARE", "TAXI", TxtB_Code.Text);
                MessageBox.Show("تبریک به نرم افزار خوش آمدین شما مبتوانید از این پس از برنامه استفاده کنید");
                Application.Restart();
            }
            else
            {
                MessageBox.Show("کد وارد شده معتبر نمیباشد...");
            }
        }
    }
}
