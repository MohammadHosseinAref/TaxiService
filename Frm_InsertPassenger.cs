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
    public partial class Frm_InsertPassenger : FrmDesign
    {
        Model.DB_taxiEntities2 db = new Model.DB_taxiEntities2();

        private void Clear_txt()
        {
            Txtb__family.Text = "";
            Txtb_address.Text = "";
            Txtb_code_home.Text = "";
            Txtb_name.Text = "";
            Txtb_name_avenue.Text = "";
            Txtb_name_code_alley.Text = "";
            Txtb_nationalCode.Text = "";
            Txtb_tell.Text = "";
        }
        private void showDGV()
        {
            dgv.DataSource = "";

            var Sort_Datagrid_p = db.Tbl_Customer.ToList().OrderByDescending(p => p.ID);

            dgv.DataSource = Sort_Datagrid_p.ToList();

        }
        public Frm_InsertPassenger()
            : base("Frm_InsertPassenger")
        {
            InitializeComponent();
        }

        private void Frm_InsertPassenger_Load(object sender, EventArgs e)
        {
            DataGridViewCellStyle style = dgv.ColumnHeadersDefaultCellStyle;
            style.ForeColor = Color.White;
            style.Font = new Font("Arial", 10, FontStyle.Bold);
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.ColumnCount = 10;
            dgv.AutoGenerateColumns = false;

            dgv.Columns[0].Name = "ID";
            dgv.Columns[0].DataPropertyName = "ID";
            dgv.Columns[0].HeaderText = "ردیف";
            dgv.Columns[0].Width = 60;
            dgv.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[1].Name = "name";
            dgv.Columns[1].DataPropertyName = "name";
            dgv.Columns[1].HeaderText = "نام ";
            dgv.Columns[1].Width = 80;
            dgv.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[2].Name = "family";
            dgv.Columns[2].DataPropertyName = "family";
            dgv.Columns[2].HeaderText = "نام خانوادگی";
            dgv.Columns[2].Width = 95;
            dgv.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[3].Name = "nationalCode";
            dgv.Columns[3].DataPropertyName = "nationalCode";
            dgv.Columns[3].HeaderText = "کد ملی";
            dgv.Columns[3].Width = 95;
            dgv.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[4].Name = "address";
            dgv.Columns[4].DataPropertyName = "address";
            dgv.Columns[4].HeaderText = "آدرس";
            dgv.Columns[4].Width = 160;
            dgv.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[5].Name = "tell";
            dgv.Columns[5].DataPropertyName = "tell";
            dgv.Columns[5].HeaderText = "شماره تماس";
            dgv.Columns[5].Width = 95;
            dgv.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[6].Name = "name_avenue";
            dgv.Columns[6].DataPropertyName = "name_avenue";
            dgv.Columns[6].HeaderText = "خیابان";
            dgv.Columns[6].Width = 80;
            dgv.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[7].Name = "name_code_alley";
            dgv.Columns[7].DataPropertyName = "name_code_alley";
            dgv.Columns[7].HeaderText = "کوچه";
            dgv.Columns[7].Width = 80;
            dgv.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[8].Name = "code_home";
            dgv.Columns[8].DataPropertyName = "code_home";
            dgv.Columns[8].HeaderText = "پلاک";
            dgv.Columns[8].Width = 80;
            dgv.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[9].Name = "code_customer";
            dgv.Columns[9].DataPropertyName = "code_customer";
            dgv.Columns[9].HeaderText = "کد اشتراک";
            dgv.Columns[9].Width = 90;
            dgv.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


            DataGridViewCheckBoxColumn DGV_checkbox = new DataGridViewCheckBoxColumn();
            DGV_checkbox.DataPropertyName = "checkboxcolumn";
            DGV_checkbox.Name = "checkboxcolumn";
            DGV_checkbox.Width = 75;
            DGV_checkbox.HeaderText = "انتخاب";

            dgv.Columns.Insert(10, DGV_checkbox);

            showDGV();
            Clear_txt();

        }

        private void btn_savePassenger_Click(object sender, EventArgs e)
        {
            try
            {

                Model.Tbl_Customer newrows = new Model.Tbl_Customer();

                if(Txtb__family.Text.Length == 0 || Txtb_address.Text.Length == 0 || Txtb_code_home.Text.Length == 0 ||
                    Txtb_name.Text.Length == 0 ||Txtb_name_avenue.Text.Length == 0 || Txtb_name_code_alley.Text.Length == 0 ||
                    Txtb_nationalCode.Text.Length == 0 || Txtb_tell.Text.Length == 0 )
                {
                    MessageBox.Show(C_String.massege(1), "خطا!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }else
                {
                    Random rand = new Random();
                    int r = rand.Next(10, 100);

                    int code = int.Parse(Txtb_code_home.Text) + r + 10;

                    newrows.name = Txtb_name.Text;
                    newrows.family=Txtb__family.Text;
                    newrows.nationalCode = Txtb_nationalCode.Text;
                    newrows.address = Txtb_address.Text;
                    newrows.tell = Txtb_tell.Text;
                    newrows.name_avenue = Txtb_name_avenue.Text;
                    newrows.name_code_alley = Txtb_name_code_alley.Text;
                    newrows.code_home = int.Parse( Txtb_code_home.Text );
                    newrows.code_customer =code;

                    db.Tbl_Customer.Add(newrows);
                    db.SaveChanges();

                    showDGV();
                    Clear_txt();
                }

            }
            catch (Exception)
            {
                MessageBox.Show(C_String.massege(2), "خطا!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            try
            {
                List<DataGridViewRow> selectedRows = (from row in dgv.Rows.Cast<DataGridViewRow>()
                                                      where Convert.ToBoolean
                                                      (row.Cells["checkboxcolumn"].Value) == true
                                                      select row).ToList();
                var ids = selectedRows.Select(x => (int)x.Cells["ID"].Value).ToList();

                var r = db.Tbl_Customer.Where(x => ids.Contains(x.ID));// records of sql table based on ids'
                int c = r.Count();
                if (c == 0)
                {
                    MessageBox.Show(C_String.massege(8), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    DialogResult dialogResult = MessageBox.Show(C_String.massege(5) + c.ToString() + C_String.massege(6), C_String.massege(7), MessageBoxButtons.YesNo);
                    if (dialogResult == DialogResult.Yes)
                    {
                        foreach (var item in r)
                        {
                            db.Tbl_Customer.Remove(item);

                        }
                    }
                    else if (dialogResult == DialogResult.No)
                    {
                    }


                    db.SaveChanges();

                    showDGV();

                    Clear_txt();
                }
            }
            catch (Exception)
            {
                MessageBox.Show(C_String.massege(2), "خطا!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
