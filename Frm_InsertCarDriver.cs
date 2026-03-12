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
    public partial class Frm_InsertCarDriver : FrmDesign
    {
        public Frm_InsertCarDriver()
            : base("Frm_InsertCarDriver")
        {
            InitializeComponent();
        }

        private void Clear_txt()
        {
            TxtB_nameCar.Text ="";
            Txtb_PlakCar.Text = "";
        }
        Model.DB_taxiEntities2 db = new Model.DB_taxiEntities2();
        private void Frm_InsertCarDriver_Load(object sender, EventArgs e)
        {
            
            ComB_NameDriver.DataSource = db.Tbl_Driver.ToList();
            ComB_NameDriver.DisplayMember = "name";
            ComB_NameDriver.ValueMember = "ID";

            ComB_ownership.DisplayMember = "nameType";
            ComB_ownership.ValueMember = "ID";
            ComB_ownership.DataSource = db.Tbl_Type_ownership.ToList();


            DataGridViewCellStyle style = dgv.ColumnHeadersDefaultCellStyle;
            style.ForeColor = Color.White;
            style.Font = new Font("Arial", 10, FontStyle.Bold);
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.ColumnCount = 4;
            dgv.AutoGenerateColumns = false;

            dgv.Columns[0].Name = "ID";
            dgv.Columns[0].DataPropertyName = "ID";
            dgv.Columns[0].HeaderText = "ردیف";
            dgv.Columns[0].Width = 80;
            dgv.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[1].Name = "name";
            dgv.Columns[1].DataPropertyName = "name";
            dgv.Columns[1].HeaderText = "نام ماشین ";
            dgv.Columns[1].Width = 143;
            dgv.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[2].Name = "numberPlate";
            dgv.Columns[2].DataPropertyName = "numberPlate";
            dgv.Columns[2].HeaderText = "پلاک ماشین";
            dgv.Columns[2].Width = 143;
            dgv.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[3].Name = "nameType";
            dgv.Columns[3].DataPropertyName = "nameType";
            dgv.Columns[3].HeaderText = "نوع مالکییت";
            dgv.Columns[3].Width = 143;
            dgv.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewCheckBoxColumn DGV_checkbox = new DataGridViewCheckBoxColumn();
            DGV_checkbox.DataPropertyName = "checkboxcolumn";
            DGV_checkbox.Name = "checkboxcolumn";
            DGV_checkbox.Width = 60;
            DGV_checkbox.HeaderText = "انتخاب";

            dgv.Columns.Insert(4, DGV_checkbox);

            showDGV();
        }
        private void showDGV()
        {
            dgv.DataSource = "";

            var Sort_Datagrid_p = db.SP_car().ToList().OrderByDescending(p => p.ID);

            dgv.DataSource = Sort_Datagrid_p.ToList();
        }
        private void btn_saveCar_Click(object sender, EventArgs e)
        {
            try
            {

                Model.Tbl_Car newrows = new Model.Tbl_Car();

                if (TxtB_nameCar.Text.Length == 0 || Txtb_PlakCar.Text.Length == 0)
                {
                    MessageBox.Show(C_String.massege(1), "خطا!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    newrows.name = TxtB_nameCar.Text;
                    newrows.numberPlate = Txtb_PlakCar.Text;
                    newrows.ownership = int.Parse(ComB_ownership.SelectedValue.ToString());
                    newrows.id_driver = int.Parse(ComB_NameDriver.SelectedValue.ToString());


                    db.Tbl_Car.Add(newrows);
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

        private void ComB_ownership_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComB_NameDriver.Enabled = true;
        }


        private void ComB_ownership_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            int id = int.Parse(ComB_ownership.SelectedValue.ToString());

            if(id == 2 )
            {
                panel_setNameDriver.Enabled = true;
            }else if (id ==1)
            {
                panel_setNameDriver.Enabled = false;
            }
        }

        private void btn_deleteCar_Click(object sender, EventArgs e)
        {
            try
            {
                List<DataGridViewRow> selectedRows = (from row in dgv.Rows.Cast<DataGridViewRow>()
                                                      where Convert.ToBoolean
                                                      (row.Cells["checkboxcolumn"].Value) == true
                                                      select row).ToList();
                var ids = selectedRows.Select(x => (int)x.Cells["ID"].Value).ToList();

                var r = db.Tbl_Car.Where(x => ids.Contains(x.ID));// records of sql table based on ids'
                int c = r.Count();
                if (c == 0)
                {
                    MessageBox.Show(C_String.massege(8) ,"اخطار" ,MessageBoxButtons.OK , MessageBoxIcon.Warning);
                }
                else
                {
                    DialogResult dialogResult = MessageBox.Show(C_String.massege(5) + c.ToString() + C_String.massege(6), C_String.massege(7), MessageBoxButtons.YesNo);
                    if (dialogResult == DialogResult.Yes)
                    {
                        foreach (var item in r)
                        {
                            db.Tbl_Car.Remove(item);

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

        string type = "driver";
        private void RB_drivere_CheckedChanged(object sender, EventArgs e)
        {
            ComB_choose.DisplayMember = "name";
            ComB_choose.ValueMember = "ID";
            ComB_choose.DataSource = db.Tbl_Driver.ToList();

            type = "driver";

            lbl_title.Text = " ماشین متعلق به راننده";
        }

        private void RB_Car_CheckedChanged(object sender, EventArgs e)
        {
            ComB_choose.DisplayMember = "name";
            ComB_choose.ValueMember = "ID";
            ComB_choose.DataSource = db.Tbl_Car.ToList();

            type = "car";
        }

        private void ComB_choose_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = int.Parse(ComB_choose.SelectedValue.ToString());
            var selectedname = "";

            if (type.Equals("driver"))
            {// اگر خواسیم براساس نام راننده سرچ کنیم باید بر اساس ای دی راننده که در جدول ماشین اسن سرچ کنیم
                try
                {

                    selectedname = db.Tbl_Car.Where(u => u.id_driver == id).Select(u => u.name).Single();

                    lbl_title.Text = "ماشینی متعلق به ";
                    lbl_name_choose.Text = selectedname.ToString();
                }
                catch (Exception)
                {
                    lbl_title.Text = "ماشینی ثبت نشده است";

                    lbl_name_choose.Text = " ";
                }
            }
            else if (type.Equals("car"))
            {
            //اگر خواسم براساس نام ماشین سرچ کنیم باید  بر اساس مالکییت که اگر 1 بود ماشین شرکت و اگر 2 بود شخصی است
                var typeownership = db.Tbl_Car.Where(u => u.ID == id).Select(u => u.ownership.ToString()).Single();

                if (int.Parse(typeownership) == 1)
                {
                    lbl_title.Text = "این ماشین مربوط به شرکت است";

                    lbl_name_choose.Text = " ";
                }
                else if (int.Parse(typeownership) == 2)
                {
                    //  ای دی راننده رو میگیریم و بعد براساس آن در جدول راننده نامش را میاریم
                    var iddriver = db.Tbl_Car.Where(u => u.ID == id).Select(u => u.id_driver).Single();

                    selectedname = db.Tbl_Driver.Where(u => u.ID == iddriver).Select(u => u.name).Single();

                    lbl_title.Text = " این ماشین مربوط به  ";
                    lbl_name_choose.Text = selectedname.ToString();
                }
            
            }
        }
    }
}
