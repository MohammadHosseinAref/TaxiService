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
    public partial class Frm_InsertDriver : FrmDesign
    {
        public Frm_InsertDriver()
            : base("Frm_InsertDriver")
        {
            InitializeComponent();
        }
        Model.DB_taxiEntities2 db = new Model.DB_taxiEntities2();

        private void showDGV()
        {
            dgv.DataSource = "";

            var Sort_Datagrid_p = db.Tbl_Driver.ToList().OrderByDescending(p => p.ID);

            dgv.DataSource = Sort_Datagrid_p.ToList();
        }
        private void Clear_txt()
        {
            TxtB_address.Text = "";
            TxtB_family.Text = "";
            TxtB_name.Text = "";
            TxtB_nationalCode.Text = "";
            TxtB_tell.Text = "";
        }
        private void Frm_InsertDriver_Load(object sender, EventArgs e)
        {
            //         DGV_showDriver.ColumnHeadersDefaultCellStyle.BackColor = Color.Red;
            DataGridViewCellStyle style = dgv.ColumnHeadersDefaultCellStyle;
            style.ForeColor = Color.White;
            style.Font = new Font("Arial", 10, FontStyle.Bold);
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.ColumnCount = 6;
            dgv.AutoGenerateColumns = false;

            dgv.Columns[0].Name = "ID";
            dgv.Columns[0].DataPropertyName = "ID";
            dgv.Columns[0].HeaderText = "ردیف";
            dgv.Columns[0].Width = 80;
            dgv.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[1].Name = "name";
            dgv.Columns[1].DataPropertyName = "name";
            dgv.Columns[1].HeaderText = "نام ";
            dgv.Columns[1].Width = 143;
            dgv.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[2].Name = "family";
            dgv.Columns[2].DataPropertyName = "family";
            dgv.Columns[2].HeaderText = "نام خانوادگی";
            dgv.Columns[2].Width = 143;
            dgv.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[3].Name = "tell";
            dgv.Columns[3].DataPropertyName = "tell";
            dgv.Columns[3].HeaderText = "شماره تماس";
            dgv.Columns[3].Width = 143;
            dgv.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[4].Name = "nationalCode";
            dgv.Columns[4].DataPropertyName = "nationalCode";
            dgv.Columns[4].HeaderText = "شماره ملی";
            dgv.Columns[4].Width = 143;
            dgv.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns[5].Name = "address";
            dgv.Columns[5].DataPropertyName = "address";
            dgv.Columns[5].HeaderText = "آدرس";
            dgv.Columns[5].Width = 143;
            dgv.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewCheckBoxColumn DGV_checkbox = new DataGridViewCheckBoxColumn();
            DGV_checkbox.DataPropertyName = "checkboxcolumn";
            DGV_checkbox.Name = "checkboxcolumn";
            DGV_checkbox.Width = 75;
            DGV_checkbox.HeaderText = "انتخاب";

            dgv.Columns.Insert(6, DGV_checkbox);

            showDGV();
        }

        private void btn_saveDriver_Click(object sender, EventArgs e)
        {
            try
            {

                Model.Tbl_Driver newrows = new Model.Tbl_Driver();
                if (TxtB_nationalCode.Text.Length >= 10 || TxtB_address.Text.Length == 0 || TxtB_family.Text.Length == 0 ||
                    TxtB_name.Text.Length == 0 || TxtB_nationalCode.Text.Length == 0 || TxtB_tell.Text.Length == 0)
                {
                    MessageBox.Show(C_String.massege(1), "خطا!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    newrows.name = TxtB_name.Text;
                    newrows.family = TxtB_family.Text;
                    newrows.nationalCode = TxtB_nationalCode.Text;
                    newrows.address = TxtB_address.Text;
                    newrows.tell = TxtB_tell.Text;

                    db.Tbl_Driver.Add(newrows);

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

        private void TxtB_nationalCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))//Only Numbers 
            {
                e.Handled = true;
            }
            else
            {
                e.Handled = false;
            }
        }

        private void TxtB_nationalCode_SizeChanged(object sender, EventArgs e)
        {

        }

        private void TxtB_name_OnValueChanged(object sender, EventArgs e)
        {
            if (TxtB_nationalCode.Text.Length == 3)
            {
                MessageBox.Show("jips");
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

                var r = db.Tbl_Driver.Where(x => ids.Contains(x.ID));// records of sql table based on ids'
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
                            db.Tbl_Driver.Remove(item);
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
