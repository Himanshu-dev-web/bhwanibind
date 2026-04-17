using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace Soft
{
    public partial class frmPurchase : Form
    {
        OleDbCommand cmd;

        public frmPurchase()
        {
            InitializeComponent();


            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();


            //================================================ 

            filllist();
            //================================================ 
            txtTAXName1.Text = GlobalCls.CGSTTax1;
            txtTAXName2.Text = GlobalCls.SGSTTax2;
            txtTAXName3.Text = GlobalCls.IGSTTax2;

            addTax();

            //================================================ 
            //if (GlobalCls._username.ToLower() == "admin")
            cmdDelete.Visible = true;
            //if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
            //    TAX3.Checked = true;
            //else
            //    TAX3.Checked = false;

            var i = maxValues();
            txtInvNo.Text = i.ToString();
            txtInvDate.Focus();
        }
        private void addTax()
        {
            if (TAX1.Checked == false)
            {
                txtRate1.Text = "0";
                txtRate1.Enabled = false;
                txtTAXName1.Enabled = false;
            }
            else
            {
                //int.TryParse(txtRate1.Text, out int value);

                //if (value == 0)
                    txtRate1.Text = GlobalCls.rate1;

                txtRate1.Enabled = true;
                txtTAXName1.Enabled = true;
            }

            if (TAX2.Checked == false)
            {
                txtRate2.Text = "0";
                txtRate2.Enabled = false;
                txtTAXName2.Enabled = false;
            }
            else
            {
                //int.TryParse(txtRate2.Text, out int value);
               //if (value == 0)
                   txtRate2.Text = GlobalCls.rate2;

                txtRate2.Enabled = true;
                txtTAXName2.Enabled = true;

            }

            if (TAX3.Checked == false)
            {
                txtRate3.Text = "0";
                txtRate3.Enabled = false;
                txtTAXName3.Enabled = false;
            }
            else
            {
                //int.TryParse(txtRate2.Text, out int value);

                //if (value == 0)
                    txtRate3.Text = GlobalCls.rate3;

                txtRate3.Enabled = true;
                txtTAXName3.Enabled = true;
            }

            total();
        }
        private void filllist()
        {
            SetState(cmd);
            SetParty(cmd);
        }
        public void SetParty(OleDbCommand cmd)
        {
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT name FROM Customer where Customer_Supplier='s' ORDER BY name";
            var rdr = cmd.ExecuteReader();
            List<string> src = new List<string>();
            while (rdr.Read())
            {
                src.Add(rdr.GetString(0));
            }
            rdr.Close();
            var autocomp = new AutoCompleteStringCollection();
            autocomp.AddRange(src.ToArray());

            txtName_billto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtName_billto.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtName_billto.AutoCompleteCustomSource = autocomp;




        }

        public void SetState(OleDbCommand cmd)
        {
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT states FROM City ORDER BY states";
            var rdr = cmd.ExecuteReader();
            List<string> src = new List<string>();
            while (rdr.Read())
            {
                src.Add(rdr.GetString(0));
            }
            rdr.Close();
            var autocomp = new AutoCompleteStringCollection();
            autocomp.AddRange(src.ToArray());
            txtState.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtState.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtState.AutoCompleteCustomSource = autocomp;
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtState_Leave(object sender, EventArgs e)
        {

        }
        void o_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (GlobalCls._variable1 != "")
            {
                txtInvNo.Text = GlobalCls._variable1;
                GlobalCls._variable1 = "";
                if (txtInvNo.Text == "")
                    maxValues();
            }
        }
        private void search_data()
        {
            #region searchData
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();

            try
            {

                cmd.CommandText = "select * " +
                            "from purchase WHERE InvoiceNo = " + txtInvNo.Text + "";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {

                    txtInvNo.Text = dr["InvoiceNo"].ToString();
                    lblBillDt.Text = dr["INV_Det"].ToString();
                    txtInvDate.Text = dr["InvoiceDate"].ToString();
                    txtState.Text = dr["State_"].ToString();
                    txtStateCode.Text = dr["State_Code"].ToString();
                    txtCity.Text = dr["City"].ToString();

                    txtName_billto.Text = dr["Name_BillTo"].ToString();
                    txtAddress_billto.Text = dr["Address_BillTo"].ToString();
                    txtAddress2_billto.Text = dr["Address2_BillTo"].ToString();
                    txtAddress3_billto.Text = dr["Address3_BillTo"].ToString();
                    txtAddress4_billto.Text = dr["Address4_BillTo"].ToString();
                    txtGST_billto.Text = dr["GST_BillTo"].ToString();
                    txtpan.Text = dr["PAN"].ToString();

                    txtState_billto.Text = dr["State_BillTo"].ToString();
                    txtStateCode_billto.Text = dr["StateCode_BillTo"].ToString();

                    txtTAmt_BeforTax.Text = dr["Tot_AmtBTax"].ToString();
                    txtAmt_CGST.Text = dr["Tot_CGSTAmt"].ToString();
                    txtAmt_SGST.Text = dr["Tot_SGSTAmt"].ToString();
                    txtAmt_IGST.Text = dr["Tot_IGSTAmt"].ToString();
                    txtTaxAmt_GST.Text = dr["Tot_TaxAmtGST"].ToString();
                    txtTAmt_AfterTax.Text = dr["Tot_AmtAfterTax"].ToString();
                    txttotal.Text = dr["Tot_Amount"].ToString();

                    txtwords.Text = dr["amtword"].ToString();
                    txtTotalValue.Text = dr["TotalValue"].ToString();
                    txtcartage.Text = dr["cartage"].ToString();
                    txtroundoff.Text = dr["RoundOff"].ToString();
                    txtrem.Text = dr["Remarks"].ToString();


                    txtTAXName1.Text = dr["TAX1_Name"].ToString();
                    txtTAXName2.Text = dr["TAX2_Name"].ToString();
                    txtTAXName3.Text = dr["TAX3_Name"].ToString();

                    txtRate1.Text = dr["CGST_per"].ToString();
                    txtRate2.Text = dr["SGST_per"].ToString();
                    txtRate3.Text = dr["IGST_per"].ToString();

                    if (dr["FilePath"].ToString().Length > 0)
                        txtFilePath.Text = dr["FilePath"].ToString();




                }
                dr.Close();
                #endregion



            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.Message);
            }

        }


        public void clearf()
        {
            txtState.Text = "UTTAR PRADESH";
            txtStateCode.Text = "09";
            txtCity.Text = "";
            txttotal.Text = "";

            txtFilePath.Text = "";


            txtName_billto.Text = "";
            txtAddress_billto.Text = "";
            txtAddress2_billto.Text = "";
            txtAddress3_billto.Text = "";
            txtGST_billto.Text = "";
            txtState_billto.Text = "";
            txtStateCode_billto.Text = "";


            txtTAmt_BeforTax.Text = "";
            txtAmt_CGST.Text = "";
            txtAmt_SGST.Text = "";
            txtAmt_IGST.Text = "";
            txtTaxAmt_GST.Text = "";
            txtTAmt_AfterTax.Text = "";
            txtwords.Text = "";

            txtTotalValue.Text = "";
            txtroundoff.Text = "";
            txtcartage.Text = "";
            txtrem.Text = "";
            txtAddress4_billto.Text = "";
            txtpan.Text = "";


            TAX1.Checked = false;
            TAX2.Checked = false;
            TAX3.Checked = false;

            //================================================ 
            txtTAXName1.Text = GlobalCls.CGSTTax1;
            txtTAXName2.Text = GlobalCls.SGSTTax2;
            txtTAXName3.Text = GlobalCls.IGSTTax2;

            addTax();


            //================================================ 



            //addCombo();

            txtInvNo.Focus();
        }
        public int maxValues()
        {
            int x1 = 1;
            var con = InitializeDb.StartConnection();
            cmd = new OleDbCommand("select max(InvoiceNo) from purchase", con);
            OleDbDataReader rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                if (rdr.GetValue(0) != DBNull.Value)
                {
                    x1 = int.Parse(rdr[0].ToString()) + 1;
                }
            }
            rdr.Close();
            return x1;

        }

        private void frmSale_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
                filllist();

        }

        private void cmdExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        public void total()
        {

            try
            {


                double CGST = 0;
                double SGST = 0;
                double IGST = 0;
                double amtbtax = 0;
                //double amtAftax = 0;

                if (txttotal.Text == "")
                    txttotal.Text = "0";

                amtbtax = Convert.ToDouble(txttotal.Text);




                //------------------------

                //txttotal.Text = Math.Round(amtbtax, 0).ToString();
                double cartage_ = 0;
                if (txtcartage.Text != "")
                {
                    cartage_ = Math.Round(Convert.ToDouble(txtcartage.Text), 0);
                    amtbtax = amtbtax + cartage_;
                }
                else
                {
                    txtcartage.Text = "0";
                }
                txtcartage.Text = cartage_.ToString();

               

                if (amtbtax > 0)
                    CGST = (amtbtax * Convert.ToDouble(txtRate1.Text) / 100);

                if (amtbtax > 0)
                    SGST = (amtbtax * Convert.ToDouble(txtRate2.Text) / 100);

                if (amtbtax > 0)
                    IGST = (amtbtax * Convert.ToDouble(txtRate3.Text) / 100);

                //=================================================================================





                txtAmt_CGST.Text = Math.Round(CGST, 2).ToString();
                txtAmt_SGST.Text = Math.Round(SGST, 2).ToString();
                txtAmt_IGST.Text = Math.Round(IGST, 2).ToString();

                txtTAmt_BeforTax.Text = Math.Round(amtbtax, 2).ToString();


                txtTaxAmt_GST.Text = (Convert.ToDouble(txtAmt_CGST.Text) + Convert.ToDouble(txtAmt_SGST.Text) + Convert.ToDouble(txtAmt_IGST.Text)).ToString();


                double amtNet = 0;
                double decValue = 0;

                txtTotalValue.Text = Math.Round(Convert.ToDouble(txtTAmt_BeforTax.Text) + Convert.ToDouble(txtTaxAmt_GST.Text), 2).ToString();
                txtroundoff.Text = Math.Round(Convert.ToDouble(txtTAmt_BeforTax.Text) + Convert.ToDouble(txtTaxAmt_GST.Text), 2).ToString();



                amtNet = Convert.ToDouble(txtroundoff.Text.ToString());
                int v1 = (int)Math.Round(amtNet);
                var v2 = Math.Round((amtNet - v1), 2);
                if (v2 <= .49)
                {
                    txtroundoff.Text = (-1 * v2).ToString();
                    decValue = (-1 * v2);
                }
                else
                {
                    txtroundoff.Text = v2.ToString();
                    decValue = v2;
                }


                if (v2.ToString() == "")
                    txtTAmt_AfterTax.Text = (amtNet).ToString();
                else
                    txtTAmt_AfterTax.Text = (amtNet + decValue).ToString();

            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.Message);
            }


        }
        private void txttotal_TextChanged(object sender, EventArgs e)
        {
            total();
        }

        private void txtName_billto_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var con = InitializeDb.StartConnection();
                var cmd = con.CreateCommand();

                cmd.CommandText = "SELECT Name,Address,City as address2,address3,GST,[State],PAN,STCode FROM Customer where name = '" + txtName_billto.Text.ToString() + "'";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {

                    txtGST_billto.Text = dr["gst"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private string CheckNumeric(string input)
        {
            if (decimal.TryParse(input, out var result))
                return result.ToString();
            return "0"; // or "NULL" if your DB allows nulls
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();

            try
            {
                var w_ = InitializeDb.toword(Convert.ToDouble(txtTAmt_AfterTax.Text));
                txtwords.Text = w_;

                #region validate
                if (txtState.Text.ToString() == "")
                {
                    MessageBox.Show("Select State .....");
                    txtState.Focus();
                    return;
                }

                if (txtState.Text.ToString() == "")
                {
                    MessageBox.Show("Select State .....");
                    txtState.Focus();
                    return;
                }
                if (txtName_billto.Text.ToString() == "")
                {
                    MessageBox.Show("Enter Receiver Name.....");
                    txtName_billto.Focus();
                    return;
                }


                #endregion validDate
                #region billAdd
                DateTime billdt;
                billdt = Convert.ToDateTime(txtInvDate.Text);
                var billdate = billdt.ToString("dd/MM/yyyy");
                var check1_value = "";
                var check2_value = "";
                var check3_value = "";

                var cgst = 0;
                var sgst = 0;
                var igst = 0;

                var IGST = "n";

                if (TAX3.Checked == true)
                {
                    IGST = "y";
                    cgst = 0;
                    sgst = 0;
                    igst = Convert.ToInt32(GlobalCls.IGST);
                }
                else
                {
                    cgst = Convert.ToInt32(GlobalCls.CGST);
                    sgst = Convert.ToInt32(GlobalCls.SGST);
                    igst = 0;

                }


                if (txtcartage.Text == "")
                    txtcartage.Text = "0";


                if (txtTAmt_BeforTax.Text == "") txtTAmt_BeforTax.Text = "0";
                if (txtAmt_CGST.Text == "") txtAmt_CGST.Text = "0";
                if (txtAmt_SGST.Text == "") txtAmt_SGST.Text = "0";
                if (txtAmt_IGST.Text == "") txtAmt_IGST.Text = "0";
                if (txtTaxAmt_GST.Text == "") txtTaxAmt_GST.Text = "0";
                if (txtTAmt_AfterTax.Text == "") txtTAmt_AfterTax.Text = "0";


                if (TAX1.Checked == true)
                    check1_value = "y";
                else
                    check1_value = "n";

                if (TAX2.Checked == true)
                    check2_value = "y";
                else
                    check2_value = "n";

                if (TAX3.Checked == true)
                    check3_value = "y";
                else
                    check3_value = "n";



                //cmd.Transaction = tran;

                cmd.CommandText = "SELECT COUNT(*) FROM purchase WHERE InvoiceNo = " + txtInvNo.Text + "";
                if ((int)cmd.ExecuteScalar() >= 0)
                {


                    cmd.CommandText = "delete from purchase WHERE InvoiceNo = " + txtInvNo.Text + "";
                    cmd.ExecuteScalar();


                }


                string query = "INSERT INTO purchase (InvoiceNo, INV_Det, InvoiceDate, State_, State_Code, City, Name_BillTo, Address_BillTo, GST_BillTo, State_BillTo, StateCode_BillTo," +
                         "Tot_AmtBTax, Tot_CGSTAmt, Tot_SGSTAmt, Tot_IGSTAmt, Tot_TaxAmtGST, Tot_AmtAfterTax, Party_Acc, Party_IFSC, inv, igst, AmtWord, TotalValue, " +
                         "RoundOff, pan, cgst_per, sgst_per, igst_per, cartage, remarks, Address2_BillTo, Address3_BillTo, Address4_BillTo, " +
                         "TAX1_Value, TAX1_Name, TAX2_Value, TAX2_Name, TAX3_Value, TAX3_Name, Tot_Amount,FilePath) VALUES (" +
                         $"'{txtInvNo.Text}', '{lblBillDt.Text}', '{billdate}', '{txtState.Text}', '{txtStateCode.Text}', '{txtCity.Text.ToUpper()}'," +
                         $"'{txtName_billto.Text}', '{txtAddress_billto.Text}', '{txtGST_billto.Text}', '{txtState_billto.Text}', '{txtStateCode_billto.Text}', " +
                         $"{CheckNumeric(txtTAmt_BeforTax.Text)}, {CheckNumeric(txtAmt_CGST.Text)}, {CheckNumeric(txtAmt_SGST.Text)}, {CheckNumeric(txtAmt_IGST.Text)}, {CheckNumeric(txtTaxAmt_GST.Text)}," +
                         $"{CheckNumeric(txtTAmt_AfterTax.Text)}, '1', '2', '{txtInvNo.Text}', {CheckNumeric(IGST)}, '{txtwords.Text}', {CheckNumeric(txtTotalValue.Text)}," +
                         $"{CheckNumeric(txtroundoff.Text)}, '{txtpan.Text}', {CheckNumeric(txtRate1.Text)}, {CheckNumeric(txtRate2.Text)}, {CheckNumeric(txtRate3.Text)}," +
                         $"{CheckNumeric(txtcartage.Text)}, '{txtrem.Text}', '{txtAddress2_billto.Text}', '{txtAddress3_billto.Text}', '{txtAddress4_billto.Text}'," +
                         $"{CheckNumeric(check1_value)}, '{txtTAXName1.Text}', {CheckNumeric(check2_value)}, '{txtTAXName2.Text}', {CheckNumeric(check3_value)}, '{txtTAXName3.Text}', {CheckNumeric(txttotal.Text)},'{txtFilePath.Text}' )";

                cmd.CommandText = query;
                cmd.ExecuteNonQuery();




                MessageBox.Show("Bill Saved  ... ");

                #endregion

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void txtInvNo_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                search_data();
                txtInvDate.Focus();
            }
            if (e.KeyCode == Keys.F2)
            {
                e.Handled = true;
                this.txtInvNo.Focus();
                feerecpt_searching d = new feerecpt_searching("purchase");
                d.FormClosed += new FormClosedEventHandler(o_FormClosed);
                d.ShowDialog(this);
            }

        }

        private void txtInvNo_TextChanged(object sender, EventArgs e)
        {
            if (GlobalCls._variable1 != null)
            {
                if (GlobalCls._variable1 != "")
                {
                    txtInvNo.Text = GlobalCls._variable1;
                    //GlobalCls._variable1 = ""; 
                    search_data();
                }
            }

        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                cmd.CommandText = "delete from purchase where InvoiceNo=" + txtInvNo.Text + "";
                cmd.ExecuteNonQuery();



                clearf();
            }
        }

        private void cmdRef_Click(object sender, EventArgs e)
        {
            var i = maxValues();
            txtInvNo.Text = i.ToString();
            txtInvDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

            clearf();


        }

        private void cmdAttchedFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                string appPath = Path.Combine(Application.StartupPath, "pdf"); // This is safe and clean

                // Make sure the "pdf" folder exists
                if (!Directory.Exists(appPath))
                {
                    Directory.CreateDirectory(appPath);
                }

                openFileDialog.Filter = "PDF and JPEG Files|*.pdf;*.jpg;*.jpeg";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtpath.Text = openFileDialog.FileName;

                    // Use Path.Combine to avoid manual string concatenation
                    string targetPath = Path.Combine(appPath, Path.GetFileName(txtpath.Text));

                    File.Copy(txtpath.Text, targetPath, true); // overwrite if exists
                    txtFilePath.Text = targetPath;
                }
            }

        }

        private void cmdPrint_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(txtFilePath.Text);
        }

        private void TAX1_CheckedChanged(object sender, EventArgs e)
        {
            addTax();
        }

        private void TAX2_CheckedChanged(object sender, EventArgs e)
        {
            addTax();
        }

        private void TAX3_CheckedChanged(object sender, EventArgs e)
        {
            addTax();
        }

        private void cmdSearch_Click(object sender, EventArgs e)
        {
            this.txtInvNo.Focus();
            feerecpt_searching d = new feerecpt_searching("purchase");
            d.FormClosed += new FormClosedEventHandler(o_FormClosed);
            d.ShowDialog(this);
        }

        private void txtRate1_TextChanged(object sender, EventArgs e)
        {
            total();
        }

        private void txtRate2_TextChanged(object sender, EventArgs e)
        {
            total();
        }

        private void txtRate3_TextChanged(object sender, EventArgs e)
        {
            total();
        }

        private void txtInvDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtrem.Focus();
            }
        }

        private void txtrem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtState_billto.Focus();
            }
        }

        private void txtName_billto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txttotal.Focus();
            }
        }

        private void txtState_billto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtName_billto.Focus();
            }
        }
    }
}