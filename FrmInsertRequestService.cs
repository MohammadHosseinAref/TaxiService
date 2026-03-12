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
    public partial class FrmInsertRequestService : FrmDesign
    {
        public FrmInsertRequestService()
            : base("FrmInsertRequestService")
        {
            InitializeComponent();
        }

        private void showDGV()
        {
            dgv.DataSource = "";

            //            var Sort_Datagrid_p = db.sp_reqest_service().ToList().OrderByDescending(p => p.id);

            dgv.DataSource = db.sp_reqest_service().ToList();

        }
        private void Clear_txt()
        {
            Txtb_Calender.Text = "";
            Txtb_codeCustomer.Text = "";
            Txtb_mabdaa.Text = "";
            Txtb_maghsad.Text = "";
            Txtb_pay.Text = "";
        }
        private void FrmInsertRequestService_Load(object sender, EventArgs e)
        {
            ComB_choose.DisplayMember = "name";
            ComB_choose.ValueMember = "ID";
            ComB_choose.DataSource = db.Tbl_Driver.ToList();


            DataGridViewCellStyle style = dgv.ColumnHeadersDefaultCellStyle;
            style.ForeColor = Color.White;
            style.Font = new Font("Arial", 10, FontStyle.Bold);
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.ColumnCount = 10;
            dgv.AutoGenerateColumns = false;

            dgv.Columns[0].Name = "ID";
            dgv.Columns[0].DataPropertyName = "ID";
            dgv.Columns[0].HeaderText = "ردیف";
            dgv.Columns[0].Width = 50;
            dgv.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[1].Name = "namedriver";
            dgv.Columns[1].DataPropertyName = "namedriver";
            dgv.Columns[1].HeaderText = "نام راننده ";
            dgv.Columns[1].Width = 110;
            dgv.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[2].Name = "nameCar";
            dgv.Columns[2].DataPropertyName = "nameCar";
            dgv.Columns[2].HeaderText = "نام ماشین";
            dgv.Columns[2].Width = 100;
            dgv.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[3].Name = "numberPlate";
            dgv.Columns[3].DataPropertyName = "numberPlate";
            dgv.Columns[3].HeaderText = "پلاک ماشین";
            dgv.Columns[3].Width = 100;
            dgv.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[4].Name = "namecustomer";
            dgv.Columns[4].DataPropertyName = "namecustomer";
            dgv.Columns[4].HeaderText = "نام مشتری";
            dgv.Columns[4].Width = 90;
            dgv.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[5].Name = "idcustumer";
            dgv.Columns[5].DataPropertyName = "idcustumer";
            dgv.Columns[5].HeaderText = "شناسه مشتری";
            dgv.Columns[5].Width = 40;
            dgv.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[6].Name = "date";
            dgv.Columns[6].DataPropertyName = "date";
            dgv.Columns[6].HeaderText = "تاریخ سفر";
            dgv.Columns[6].Width = 100;
            dgv.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[7].Name = "mabda";
            dgv.Columns[7].DataPropertyName = "mabda";
            dgv.Columns[7].HeaderText = "مبدا";
            dgv.Columns[7].Width = 150;
            dgv.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[8].Name = "maghsad";
            dgv.Columns[8].DataPropertyName = "maghsad";
            dgv.Columns[8].HeaderText = "مقصد";
            dgv.Columns[8].Width = 150;
            dgv.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[9].Name = "cost";
            dgv.Columns[9].DataPropertyName = "cost";
            dgv.Columns[9].HeaderText = "هزینه";
            dgv.Columns[9].Width = 90;
            dgv.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


            DataGridViewCheckBoxColumn DGV_checkbox = new DataGridViewCheckBoxColumn();
            DGV_checkbox.DataPropertyName = "checkboxcolumn";
            DGV_checkbox.Name = "checkboxcolumn";
            DGV_checkbox.Width = 60;
            DGV_checkbox.HeaderText = "انتخاب";

            dgv.Columns.Insert(10, DGV_checkbox);

            showDGV();

        }
        Model.DB_taxiEntities2 db = new Model.DB_taxiEntities2();
        int idcustomer;
        private void btn_search_Click(object sender, EventArgs e)
        {
            try
            {
                var id_customer = db.Tbl_Customer.Where(u => u.code_customer.ToString() == Txtb_codeCustomer.Text).Select(u => u.ID).Single();

                idcustomer = int.Parse(id_customer.ToString());

                var name = db.Tbl_Customer.Where(u => u.code_customer.ToString() == Txtb_codeCustomer.Text).Select(u => u.name).Single();

                var address = db.Tbl_Customer.Where(u => u.code_customer.ToString() == Txtb_codeCustomer.Text).Select(u => u.address).Single();

                var nameAvenue = db.Tbl_Customer.Where(u => u.code_customer.ToString() == Txtb_codeCustomer.Text).Select(u => u.name_avenue).Single();

                var name_code_alley = db.Tbl_Customer.Where(u => u.code_customer.ToString() == Txtb_codeCustomer.Text).Select(u => u.name_code_alley).Single();

                var code_home = db.Tbl_Customer.Where(u => u.code_customer.ToString() == Txtb_codeCustomer.Text).Select(u => u.code_home).Single();

                var tel = db.Tbl_Customer.Where(u => u.code_customer.ToString() == Txtb_codeCustomer.Text).Select(u => u.tell).Single();

                lbl_name.Text = name.ToString();

                Txtb_mabdaa.Text = address.ToString() + " - " + nameAvenue.ToString() + "  " +
                    name_code_alley.ToString() + "  " + code_home.ToString();


                btn_save.Enabled = true;
            }
            catch (Exception)
            {
                MessageBox.Show(C_String.massege(9), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        int id_Driver, id_Car;
        private void ComB_choose_SelectedIndexChanged(object sender, EventArgs e)
        {
            id_Driver = int.Parse(ComB_choose.SelectedValue.ToString());

            try
            {

                var nameCar = db.Tbl_Car.Where(u => u.id_driver == id_Driver).Select(u => u.name).Single();

                var id_C = db.Tbl_Car.Where(u => u.id_driver == id_Driver).Select(u => u.ID).Single();

                id_Car = int.Parse(id_C.ToString());

                lbl_nameCar.Text = nameCar.ToString();

            }
            catch (Exception)
            {
                lbl_nameCar.Text = "....";
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                if(Txtb_pay.Text.Length == 0 || Txtb_maghsad.Text.Length == 0 
                    || Txtb_mabdaa.Text.Length == 0 || Txtb_codeCustomer.Text.Length == 0 ||
                    Txtb_Calender.Text.Length == 0 )
                {
                    MessageBox.Show(C_String.massege(1), "!!!خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                 
                else if (lbl_nameCar.Text.Equals("...."))
                {
                    MessageBox.Show(C_String.massege(4), "!!!خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }   
                else
                {
                    Model.Tbl_Request newrows = new Model.Tbl_Request();

                    newrows.cost = Txtb_pay.Text;
                    newrows.date = Convert.ToDateTime(Txtb_Calender.Miladi);
                    newrows.id_car = id_Car;
                    newrows.id_customer = idcustomer;
                    newrows.id_driver = id_Driver;
                    newrows.mabda = Txtb_mabdaa.Text;
                    newrows.maghsad = Txtb_maghsad.Text;

                    db.Tbl_Request.Add(newrows);
                    db.SaveChanges();

                    showDGV();
                    Clear_txt();
                }

            }
            catch (Exception)
            {
                MessageBox.Show(C_String.massege(2), "!!!خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                var r = db.Tbl_Request.Where(x => ids.Contains(x.ID));// records of sql table based on ids'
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
                            db.Tbl_Request.Remove(item);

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
                MessageBox.Show(C_String.massege(2), "!!!خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



    }
}
