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
    public partial class Frm_Direction : FrmDesign
    {
        public Frm_Direction():base("Frm_InsertDirection")
        {
            InitializeComponent();
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            String city = Txtb_city.Text;
            String mahale = Txtb_direction.Text;

            try
            {
                StringBuilder querysearch = new StringBuilder();//maps.google.com/maps?q=
                querysearch.Append("https://www.google.com/maps/@29.5193078,52.3621685,10z");

                if (city != String.Empty)
                {
                    querysearch.Append(city + "," + "+");
                }
                if (mahale != String.Empty)
                {
                    querysearch.Append(mahale + "," + "+");
                }
                webBrowser1.Navigate(querysearch.ToString());
            }
            catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }
        }
    }
}
