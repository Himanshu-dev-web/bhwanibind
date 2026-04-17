using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;  
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace Soft
{
    public partial class frmPurchaseContract : Form
    {
        ClassLib cl;
        OleDbCommand cmd;
        OleDbDataReader dr;
        public frmPurchaseContract()
        {
            InitializeComponent();
            cmd = new OleDbCommand();
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
           
            cl = new ClassLib(); 
            cl.SetCust_Suggest(txtCName);
            cl.SetFirm_Suggest(txtRemarks);

            cmd.CommandText = "SELECT productName FROM Product group by productName";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                this.cboProduct.Items.Add(dr.GetString(0));
            }
            dr.Close();

            cmd.CommandText = "SELECT name FROM firm where Category='firm' order by name";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                this.cbofirm.Items.Add(dr.GetString(0));
            }
            dr.Close();


           cmd.CommandText = "SELECT name FROM firm where Category='packing' order by name";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                this.cboPacking.Items.Add(dr.GetString(0));
            }
            dr.Close();


            cmd.CommandText = "SELECT name FROM firm where Category='delivery' order by name";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                this.cboDelivery.Items.Add(dr.GetString(0));
            }
            dr.Close();


            



            AddList();
            
            var i = maxValues();
            txtSNo.Text = i.ToString();
       }
        private void AddList()
        {
            double value;
            #region ListSearch
            DateTime dt;
            var con = InitializeDb.StartConnection();
            con.CreateCommand();
            if (txtsearch.TextLength > 0)
            {
                cmd.CommandText = "SELECT PurNo,PurDate FROM Purchase_Import where PurNo like  '" + txtsearch.Text + "%' order by PurNo";
            }
            else
            {
                cmd.CommandText = "SELECT PurNo,PurDate FROM Purchase_Import  order by PurNo";
            }


            dr.Close();
            dr = cmd.ExecuteReader();
            this.listBox1.Items.Clear();
            while (dr.Read())
            {
                value = Int16.Parse(dr["PurNo"].ToString());
                dt = Convert.ToDateTime(dr["PurDate"].ToString());
                this.listBox1.Items.Add(value.ToString("0000") + "     ----     " + dt.ToString("dd/MM/yyyy"));
            }
            dr.Close();
            #endregion
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
        private void cmdAdd_Click(object sender, EventArgs e)
        {
            frmCustomer fm = new frmCustomer();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }
        private void cmdAddPro_Click(object sender, EventArgs e)
        {
            frmProduct fm = new frmProduct();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            #region validate
            if (this.txtCName.Text == "")
            {
                MessageBox.Show("Select The Party Name ....");
                this.txtCName.Focus();
                return;
            }
            if (this.cboProduct.Text == "")
            {
                MessageBox.Show("Select The Product Name ....");
                this.cboProduct.Focus();
                return;
            }

            if (this.txtQuatRef.Text == "")
            {
                MessageBox.Show("Enter The Quatation Reference ....");
                this.txtQuatRef.Focus();
                return;
            }
            if (this.txtPSzie.Text == "")
            {
                MessageBox.Show("Enter The Product Size ....");
                txtPSzie.Focus();
                return;
            }
            if (this.cbofirm.Text == "")
            {
                MessageBox.Show("Select The Firm Name ....");
                cbofirm.Focus();
                return;
            }
            if (this.txtQty.Text == "")
            {
                MessageBox.Show("Enter The Quantity ....");
                cbofirm.Focus();
                return;
            }

            #endregion
            #region save

            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();

            try
            {

                
            var day_14="";
            var Palace="";
            var FrieghtUpto="";
            var Org_inv="";
            var Org_packing="";
            var insu="";
            var Certificate = "";
            var BL="";
            var Test="";

            if (check_14day.Checked) day_14 = check_14day.Text.ToString(); else day_14 = "-";
            if (check_place.Checked) Palace = check_place.Text.ToString(); else Palace = "-";
            if (chec_freight.Checked) FrieghtUpto = chec_freight.Text.ToString(); else FrieghtUpto = "-";
            if (check_orginalinv.Checked) Org_inv = check_orginalinv.Text.ToString(); else Org_inv = "-";
            if (check_orginalPack.Checked) Org_packing = check_orginalPack.Text.ToString(); else Org_packing = "-";
            if (check_insu.Checked) insu = check_insu.Text.ToString(); else insu = "-";
            if (check_Certi.Checked) Certificate = check_Certi.Text.ToString(); else Certificate = "-";
            if (check_BL.Checked) BL = check_Certi.Text.ToString(); else BL = "-";
            if (check_TestCert.Checked) Test = check_TestCert.Text.ToString(); else Test = "-";

                cmd.CommandText = "SELECT COUNT(*) FROM Purchase_Import WHERE PurNo = " + txtSNo.Text.ToString() + "";
                if ((int)cmd.ExecuteScalar() == 0)
                {
                    cmd.CommandText = "INSERT INTO Purchase_Import" +
                    "(PurNo, PurDate, CustomerName,QuatationRef, ProductName, ProductSize, Quantity, unit, Weight, Price1, Price2," +
                    "Price3, Packing1, Packing2, Delivery, PaymentTerm, Remarks, FirmName, IECCOde, [14_day], Palace," +
                    "FrieghtUpto, Org_inv, Org_packing, insu, Certificate, BL, Test,Place_of_final,Frupto)" +
                    " VALUES(" + txtSNo.Text + ",'" + StDates.Value + "','" + txtCName.Text + "','" + txtQuatRef.Text + "'," +
                    "'" + cboProduct.Text + "','" + txtPSzie.Text + "','" + txtQty.Text + "'," +
                    "'" + cbounit.Text + "','" + txtweight.Text + "','" + cboPrice.Text + "'," +
                    "'" + cboPrice1.Text + "','" + cboPrice2.Text + "','" + cboPacking.Text + "'," +
                    "'" + txtPacking1.Text + "','" + cboDelivery.Text + "','" + txtPayment.Text + "'," +
                    "'" + txtRemarks.Text + "','" + cbofirm.Text + "','" + txtICECode.Text + "'," +
                    "'" + day_14 + "','" + Palace + "','" + FrieghtUpto + "'," +
                    "'" + Org_inv + "','" + Org_packing + "','" + insu + "'," +
                    "'" + Certificate + "','" + BL + "','" + Test + "','" + txtPlace + "','" + txtFrieght  + "')";
                    cmd.ExecuteNonQuery();
                     MessageBox.Show("Record Saved ....");
                }
                else
                {
                    cmd.CommandText = "update Purchase_Import set " +
                    "PurDate='" + StDates.Value + "'," +
                    "CustomerName='" + txtCName.Text + "'," +
                    "QuatationRef='" + txtQuatRef.Text + "'," +
                    "ProductName='" + cboProduct.Text + "'," +
                    "ProductSize='" + txtPSzie.Text + "'," +
                    "Quantity='" + txtQty.Text + "'," +
                    "unit='" + cbounit.Text + "'," +
                    "Weight='" + txtweight.Text + "'," +
                    "Price1='" + cboPrice.Text + "'," +
                    "Price2='" + cboPrice1.Text + "'," +
                    "Price3='" + cboPrice2.Text + "'," +
                    "Packing1='" + cboPacking.Text + "'," +
                    "Packing2='" + txtPacking1.Text + "'," +
                    "Delivery='" + cboDelivery.Text + "'," +
                    "PaymentTerm='" + txtPayment.Text + "'," +
                    "Remarks='" + txtRemarks.Text + "'," +
                    "FirmName='" + cbofirm.Text + "'," +
                    "IECCOde='" + txtICECode.Text + "'," +
                    " [14_day]='" + day_14  + "'," +
                    "Palace='" + Palace  + "',"+
                    "FrieghtUpto='" + FrieghtUpto + "'," +
                    "Org_inv='" + Org_inv + "'," +
                    "Org_packing='" + Org_packing + "'," +
                    "insu='" + insu + "'," +
                    "Certificate='" + Certificate + "'," +
                    "BL='" + BL + "'," +
                    "Place_of_final='" + txtPlace.Text  + "'," +
                    "Frupto='" + txtFrieght.Text  + "'," +
                    "Test='" + Test + "' where PurNo =" + txtSNo.Text.ToString() + "";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Updated ....");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            #endregion
        }
        private void SearchData()
        {
            #region search
            try
            {
                var str1 = "";
                var con = InitializeDb.StartConnection();
                
                cmd = con.CreateCommand();
                str1 = listBox1.Text.ToString();
                int i = str1.IndexOf("---");
                string d = str1.Substring(0, i);
                DateTime dt;
               
                cmd.CommandText = "SELECT * FROM Purchase_Import WHERE PurNo = " + Int16.Parse(d) + "";
                var dr = cmd.ExecuteReader();
                if (dr.Read())
                {

                    dt = Convert.ToDateTime(dr["PurDate"].ToString());
                    StDates.Value = dt;
                    txtSNo.Text = dr["PurNo"].ToString();
                    txtCName.Text = dr["CustomerName"].ToString();
                    txtQuatRef.Text = dr["QuatationRef"].ToString();  
                    cboProduct.Text = dr["ProductName"].ToString();
                    txtPSzie.Text = dr["ProductSize"].ToString();
                    txtQty.Text = dr["Quantity"].ToString();
                    cbounit.Text = dr["unit"].ToString();
                    txtweight.Text = dr["Weight"].ToString();
                    cboPrice.Text = dr["Price1"].ToString();
                    cboPrice1.Text = dr["Price2"].ToString();
                    cboPrice2.Text = dr["Price3"].ToString();
                    cboPacking.Text = dr["Packing1"].ToString();
                    txtPacking1.Text = dr["Packing2"].ToString();
                    cboDelivery.Text = dr["Delivery"].ToString();
                    txtPayment.Text = dr["PaymentTerm"].ToString();
                    txtRemarks.Text = dr["Remarks"].ToString();
                    cbofirm.Text = dr["FirmName"].ToString();
                    txtICECode.Text = dr["IECCode"].ToString();

                    txtPlace.Text  = dr["Place_of_final"].ToString();
                    txtFrieght.Text  = dr["Frupto"].ToString();
               


                    var day_14 = dr["14_day"].ToString();
                    if (day_14.Length > 1) check_14day.Checked = true; else check_14day.Checked = false;
                   
                    var Palace = dr["Palace"].ToString();
                    if (Palace.Length > 1) check_place.Checked = true; else check_place.Checked = false;

                    var FrieghtUpto = dr["FrieghtUpto"].ToString();
                    if (FrieghtUpto.Length > 1) chec_freight.Checked = true;else chec_freight.Checked = false;

                    var Org_inv = dr["Org_inv"].ToString();
                    if (Org_inv.Length > 1) check_orginalinv.Checked = true;else check_orginalinv.Checked = false;

                    var Org_packing = dr["Org_packing"].ToString();
                    if (Org_packing.Length > 1) check_orginalPack.Checked = true;else check_orginalPack.Checked = false;

                    var insu = dr["insu"].ToString();
                    if (insu.Length > 1) check_insu.Checked = true; else check_insu.Checked = false;

                    var Certificate = dr["Certificate"].ToString();
                    if (Certificate.Length > 1) check_Certi.Checked = true; else check_Certi.Checked = false;

                    var BL = dr["BL"].ToString();
                    if (BL.Length > 1) check_BL.Checked = true; else check_BL.Checked = false;


                    var Test = dr["Test"].ToString();
                    if (Test.Length > 1) check_TestCert.Checked = true; else check_TestCert.Checked = false;
                    
                }

                dr.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            #endregion
        }
        public int maxValues()
        {
            #region maxvalue
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            int x1 = 1;
            cmd.CommandText = "select max(PurNo) from Purchase_Import";
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                if (dr.GetValue(0) != DBNull.Value)
                {
                    x1 = int.Parse(dr[0].ToString()) + 1;
                }
            }
            dr.Close(); 
            return x1;
            
            #endregion
       }
        private void cmdRef_Click(object sender, EventArgs e)
        {
            AddList();
            cl.ResetFields(this);
            var i = maxValues();
            txtSNo.Text = i.ToString();
            StDates.Focus();
            this.textBox2.Text = "We have bought from you subject to our standard terms and conditions the goods details below.";
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            SearchData();
        }
        private void frmPurchaseContract_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }
        private void cmdPrint_Click(object sender, EventArgs e)
        {
            CR_show cr = new CR_show();
            cr.case_condtion = "pimp";
            cr.where_condtion = txtSNo.Text.ToString();
            if (txtSNo.Text != "")
            {
                Cursor.Current = Cursors.WaitCursor;
                cr.Show();
                Cursor.Current = Cursors.Default;
            }

        }
        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (txtCName.Text.ToString() == "") { return; }
            if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    var con = InitializeDb.StartConnection();
                    cmd = con.CreateCommand();
                    cmd.CommandText = "delete from Purchase_Import WHERE PurNo = " + txtSNo.Text + "";
                    cmd.ExecuteNonQuery();
                    cmdRef_Click(sender, e);
                }
                catch (Exception ex)
                { MessageBox.Show(ex.Message); }
            }
  }

        private void cmdaddfirm_Click(object sender, EventArgs e)
        {
            GlobalCls.isfirm = true;
            InitializeDb._category = "firm";
            frmFirm fm = new frmFirm();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }

        private void cmdPack_Click(object sender, EventArgs e)
        {
            GlobalCls.isfirm = false;
            InitializeDb._category = "packing";
            frmFirm fm = new frmFirm();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }

        private void cmdDelivery_Click(object sender, EventArgs e)
        {
            GlobalCls.isfirm = false;
            InitializeDb._category = "delivery";
            frmFirm fm = new frmFirm();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            AddList(); 
        }

        private void txtSNo_TextChanged(object sender, EventArgs e)
        {

        }
}
}
