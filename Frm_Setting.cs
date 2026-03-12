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
    public partial class Frm_Setting : FrmDesign
    {
        public Frm_Setting()
            : base("Frm_Setting")
        {
            InitializeComponent();
        }

        int a = -1;
        String set_color = "";
        private void btn_next_Click(object sender, EventArgs e)
        {
            a++;
            if (a == 0)
            {
                this.BackColor = Color.DarkMagenta;
                set_color = "DarkMagenta";
            }
            else if (a == 1)
            {
                this.BackColor = Color.SeaGreen;
                set_color = "SeaGreen";
            }
            else if (a == 2)
            {
                this.BackColor = Color.FromArgb(18, 56, 96);
                set_color = "18, 56, 96";
            }
            else if (a == 3)
            {
                this.BackColor = Color.LightGoldenrodYellow;
                set_color = "LightGoldenRodYellow";
            }
            else if (a == 4)
            {
                this.BackColor = Color.Aqua;
                set_color = "Aqua";
            }
            else if (a == 5)
            {
                this.BackColor = Color.SpringGreen;
                set_color = "SpringGreen";
            }
            else if (a == 6)
            {
                this.BackColor = Color.MistyRose;
                set_color = "MistyRose";
            }
            else if (a == 7)
            {
                this.BackColor = Color.FromArgb(37, 46, 52);
                a = -1;
                set_color = "37, 46, 52";
            }

        }

        Model.DB_taxiEntities2 db = new Model.DB_taxiEntities2();
        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {

            var query_update = db.Tbl_setting.ToList().Find(x => x.ID == 2);
            query_update.colorname = set_color;

            db.SaveChanges();
            MessageBox.Show( "تغیرات اعمال شد","نتیجه");
            }
            catch (Exception)
            {
                MessageBox.Show("خطا" ,"نتیجه");
            }

        }

        private void Frm_Setting_Load(object sender, EventArgs e)
        {

        }

        private void Btn_saveLock_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtB_username.Text.Length == 0 || txtB_password.Text.Length == 0)
                {

                }
                else
                {
                    var query_update = db.Tbl_setting.ToList().Find(x => x.ID == 2);

                    query_update.username = txtB_username.Text;
                    query_update.pass = txtB_password.Text;

                    query_update.set_login = 1;
                    db.SaveChanges();
                    MessageBox.Show("تغیرات اعمال شد", "نتیجه");
                }
            }
            catch
            {
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
