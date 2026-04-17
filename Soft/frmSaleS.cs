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
    public partial class frmSaleS : Form
    {
        OleDbCommand cmd;
        public frmSaleS()
        {
            InitializeComponent();
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT BillDet FROM setup1";
            var rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                lblBillDt.Text = rdr.GetString(0);
            }
            rdr.Close();

            txtInvDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtDateSupply.Text = DateTime.Now.ToString("dd/MM/yyyy"); 

            filllist(); 
            addCombo();

            if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                check_IGST.Checked = true;
            else
                check_IGST.Checked = false;


            var i = maxValues();
            txtInvNo.Text = i.ToString();
            
            if (GlobalCls._username.ToLower() == "admin")
                cmdDelete.Visible = true;   


        }
        private void filllist()
        {
            SetState(cmd);
            SetParty(cmd);
        }
        public int maxValues()
        {
            int x1 = 1;
            var con = InitializeDb.StartConnection();
            cmd = new OleDbCommand("select max(InvoiceNo) from Sale_S", con);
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
        private void addCombo()
        {
            #region fillcombo
            //dgv.Rows.Clear();

            DataGridViewComboBoxColumn dgvCmb = new DataGridViewComboBoxColumn();
            DataGrid d = new DataGrid();
            dgvCmb.HeaderText = "Name of Product";


            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT ItemName FROM ItemMaster ORDER BY ItemName";
            var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                dgvCmb.Items.Add(rdr.GetString(0));
            }
            rdr.Close();


            dgvCmb.Name = "ProductName";
            dgv.Columns.Add(dgvCmb);

            var col2 = new DataGridViewTextBoxColumn();
            col2.HeaderText = "HSN ACS";
            col2.Name = "HSN";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col2 });

            var col3 = new DataGridViewTextBoxColumn();
            col3.HeaderText = "UOM";
            col3.Name = "UOM";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col3 });

            var col4 = new DataGridViewTextBoxColumn();
            col4.HeaderText = "Wt./Qty";
            col4.Name = "Wt./Qty";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col4 });

            var col5 = new DataGridViewTextBoxColumn();
            col5.HeaderText = "Rate";
            col5.Name = "Rate";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col5 });

            var col6 = new DataGridViewTextBoxColumn();
            col6.HeaderText = "Amount";
            col6.Name = "Amount";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col6 });

            var col7 = new DataGridViewTextBoxColumn();
            col7.HeaderText = "LessDis";
            col7.Name = "LessDis";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col7 });

            var col8 = new DataGridViewTextBoxColumn();
            col8.HeaderText = "Tax.Value";
            col8.Name = "Tax.Value";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col8 });

            var col9 = new DataGridViewTextBoxColumn();
            col9.HeaderText = "CGST:Rate";
            col9.Name = "CGST:Rate";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col9 });

            var col10 = new DataGridViewTextBoxColumn();
            col10.HeaderText = "CGST:Amt";
            col10.Name = "CGST:Amt";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col10 });


            var col11 = new DataGridViewTextBoxColumn();
            col11.HeaderText = "SGST:Rate";
            col11.Name = "SGST:Rate";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col11 });

            var col12 = new DataGridViewTextBoxColumn();
            col12.HeaderText = "SGST:Amt";
            col12.Name = "SGST:Amt";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col12 });


            var col13 = new DataGridViewTextBoxColumn();
            col13.HeaderText = "IGST:Rate";
            col13.Name = "IGST:Rate";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col13 });

            var col14 = new DataGridViewTextBoxColumn();
            col14.HeaderText = "IGST:Amt";
            col14.Name = "IGST:Amt";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col14 });

            var col15 = new DataGridViewTextBoxColumn();
            col15.HeaderText = "Total";
            col15.Name = "Total";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col15 });



            dgv.Columns[0].Width = 160;
            dgv.Columns[1].Width = 50;
            dgv.Columns[2].Width = 50;
            dgv.Columns[3].Width = 55;
            dgv.Columns[4].Width = 45;
            dgv.Columns[5].Width = 55;
            dgv.Columns[6].Width = 50;
            dgv.Columns[7].Width = 55;
            dgv.Columns[8].Width = 60;
            dgv.Columns[9].Width = 60;
            dgv.Columns[10].Width = 60;
            dgv.Columns[11].Width = 60;
            dgv.Columns[12].Width = 60;
            dgv.Columns[13].Width = 60;
            dgv.Columns[14].Width = 60;


            #endregion
        }
        public void SetParty(OleDbCommand cmd)
        {
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT name FROM Customer ORDER BY name";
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

            txtName_Shippto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtName_Shippto.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtName_Shippto.AutoCompleteCustomSource = autocomp;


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
        private void cmdPrint_Click(object sender, EventArgs e)
        {
            CR_show cr = new CR_show();
            cr.case_condtion = "sinvs";
            cr.where_condtion = txtInvNo.Text.ToString();
            cr.invType = cboinvtype.Text.ToString();
            if (this.checkPV1.Checked == false )
                cr.directprint = "y";
            else
                cr.directprint = "n";

            if (txtInvNo.Text != "")
            {
                Cursor.Current = Cursors.WaitCursor;
                cr.Show();
                Cursor.Current = Cursors.Default;
            }
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {


            var w_ = InitializeDb.toword(Convert.ToDouble(txtTAmt_AfterTax.Text));
            txtwords.Text = w_;

            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();
            # region validate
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

            if (txtName_Shippto.Text.ToString() == "")
            {
                MessageBox.Show("Enter Consignee Name.....");
                txtName_Shippto.Focus();
                return;
            }



            #endregion validDate
            # region billAdd
            DateTime billdt;
            billdt = Convert.ToDateTime(txtInvDate.Text);
            var billdate = billdt.ToString("dd/MM/yyyy");

            var IGST = "n";
            var cgst = 0;
            var sgst = 0;
            var igst = 0;

            if (check_IGST.Checked == true)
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


            if (txtQty.Text == "")
                txtQty.Text = "0";
            if (txtTAmt_BeforTax.Text == "") txtTAmt_BeforTax.Text = "0";
            if (txtAmt_CGST.Text == "") txtAmt_CGST.Text = "0";
            if (txtAmt_SGST.Text == "") txtAmt_SGST.Text = "0";
            if (txtAmt_IGST.Text == "") txtAmt_IGST.Text = "0";
            if (txtTaxAmt_GST.Text == "") txtTaxAmt_GST.Text = "0";
            if (txtTAmt_AfterTax.Text == "") txtTAmt_AfterTax.Text = "0";

            cmd.CommandText = "SELECT COUNT(*) FROM Sale_S WHERE InvoiceNo = " + txtInvNo.Text + "";
            if ((int)cmd.ExecuteScalar() >= 0)
            {
                cmd.CommandText = "delete from Sale_S WHERE InvoiceNo = " + txtInvNo.Text + "";
                cmd.ExecuteScalar();
                cmd.CommandText = "delete from SaleDet_S WHERE InvoiceNo = " + txtInvNo.Text + "";
                cmd.ExecuteScalar();

            }


            cmd.CommandText = "INSERT INTO Sale_S(InvoiceNo,INV_Det,InvoiceDate,State_,State_Code," +
                "City,TransportMode,VehicleNumber,DateOffSupply,PlaceOfSupply,Name_BillTo," +
                "Address_BillTo,GST_BillTo,State_BillTo,StateCode_BillTo,Name_ShippTo," +
                "Address_ShippTo,GST_ShippTo,State_ShippTo,StateCode_ShippTo,Tot_Qty," +
                "Tot_AmtBTax,Tot_CGSTAmt,Tot_SGSTAmt," +
                "Tot_IGSTAmt,Tot_TaxAmtGST,Tot_AmtAfterTax,Party_Acc,Party_IFSC,inv,igst,amtword,TotalValue,RoundOff,pan,cgst_per,sgst_per,igst_per,cartage,remarks" +
                ") VALUES('" +
                txtInvNo.Text + "', '" + lblBillDt.Text + "','" + billdate +
                "','" + txtState.Text + "', '" + txtStateCode.Text + "','" + txtCity.Text.ToUpper()  +
                "','" + txtTransMode.Text + "', '" + txtVehicle.Text + "','" + txtDateSupply.Text +
                "','" + txtPlaceofSupply.Text + "', '" + txtName_billto.Text + "','" + txtAddress_billto.Text +
                "','" + txtGST_billto.Text + "', '" + txtState_billto.Text + "','" + txtStateCode_billto.Text +
                "','" + txtName_Shippto.Text + "', '" + txtAddress_Shippto.Text + "','" + txtGST_Shippto.Text +
                "','" + txtState_shippto.Text + "', '" + txtStateCode_shippto.Text +
                "'," + txtQty.Text + ", " + txtTAmt_BeforTax.Text + "," + txtAmt_CGST.Text +
                "," + txtAmt_SGST.Text + ", " + txtAmt_IGST.Text + "," + txtTaxAmt_GST.Text + "," + txtTAmt_AfterTax.Text +
                ",'1','2','" + txtInvNo.Text + "','" + IGST + "','" + txtwords.Text + "'," + txtTotalValue.Text + "," + txtroundoff.Text + ",'" + txtpan.Text + "'," + cgst + "," + sgst  + "," + igst + "," + txtcartage.Text + ",'" + txtrem.Text  + "')";
            cmd.ExecuteNonQuery();


            //================================================================

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[14].Value != null)
                {
                    if (row.Cells[1].Value == null)
                        row.Cells[1].Value = "-";

                    if (row.Cells[2].Value == null)
                        row.Cells[2].Value = "-";

                    if (row.Cells[6].Value == null)
                        row.Cells[6].Value = "0";


                    cmd.CommandText = "insert into SaleDet_S(InvoiceNo,ProductName,HSN,UOM,Qty,Rate,Amount," +
                        "LessDis,TaxableValue,CGST_Rate,CGST_Amt,SGST_Rate,SGST_Amt,IGST_Rate,IGST_Amt,Total) " +
                        " values(" + txtInvNo.Text +
                        ",'" + row.Cells[0].Value.ToString() + "','" + row.Cells[1].Value.ToString() +
                        "','" + row.Cells[2].Value.ToString() + "'," + row.Cells[3].Value.ToString() +
                        "," + row.Cells[4].Value.ToString() + "," + row.Cells[5].Value.ToString() +
                        "," + row.Cells[6].Value.ToString() + "," + row.Cells[7].Value.ToString() +
                        "," + row.Cells[8].Value.ToString() + "," + row.Cells[9].Value.ToString() +
                        "," + row.Cells[10].Value.ToString() + "," + row.Cells[11].Value.ToString() +
                        "," + row.Cells[12].Value.ToString() + "," + row.Cells[13].Value.ToString() +
                        "," + row.Cells[14].Value.ToString() + ")";
                    cmd.ExecuteNonQuery();
                }


            }
            //================================================================


            MessageBox.Show("Bill Saved  ... ");

            #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void frmSale_Load(object sender, EventArgs e)
        {

        }
        private void cmdRef_Click(object sender, EventArgs e)
        {
            var i = maxValues();
            txtInvNo.Text = i.ToString();
      }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();  
        }
        private void cmdRef_Click_1(object sender, EventArgs e)
        {
            var i = maxValues();
            txtInvNo.Text = i.ToString();
            txtInvDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            clearf();
            txtDateSupply.Text = DateTime.Now.ToString("dd/MM/yyyy"); 

        }
        private void search_data()
        {
            #region searchData
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();

            try
            {

                cmd.CommandText = "select InvoiceNo,INV_Det,InvoiceDate,State_,State_Code," +
                            "City,TransportMode,VehicleNumber,DateOffSupply,PlaceOfSupply,Name_BillTo," +
                            "Address_BillTo,GST_BillTo,State_BillTo,StateCode_BillTo,Name_ShippTo," +
                            "Address_ShippTo,GST_ShippTo,State_ShippTo,StateCode_ShippTo,Tot_Qty," +
                            "Tot_AmtBTax,Tot_CGSTAmt,Tot_SGSTAmt," +
                            "Tot_IGSTAmt,Tot_TaxAmtGST,Tot_AmtAfterTax,igst,amtword,TotalValue,RoundOff,cartage,remarks from Sale_S WHERE InvoiceNo = " + txtInvNo.Text + "";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {

                    txtInvNo.Text = dr["InvoiceNo"].ToString();
                    lblBillDt.Text = dr["INV_Det"].ToString();
                    txtInvDate.Text = dr["InvoiceDate"].ToString();
                    txtState.Text = dr["State_"].ToString();
                    txtStateCode.Text = dr["State_Code"].ToString();
                    txtCity.Text = dr["City"].ToString();
                    txtTransMode.Text = dr["TransportMode"].ToString();
                    txtVehicle.Text = dr["VehicleNumber"].ToString();
                    txtDateSupply.Text = dr["DateOffSupply"].ToString();
                    txtPlaceofSupply.Text = dr["PlaceOfSupply"].ToString();

                    txtName_billto.Text = dr["Name_BillTo"].ToString();
                    txtAddress_billto.Text = dr["Address_BillTo"].ToString();
                    txtGST_billto.Text = dr["GST_BillTo"].ToString();
                    txtState_billto.Text = dr["State_BillTo"].ToString();
                    txtStateCode_billto.Text = dr["StateCode_BillTo"].ToString();

                    txtName_Shippto.Text = dr["Name_ShippTo"].ToString();
                    txtAddress_Shippto.Text = dr["Address_ShippTo"].ToString();
                    txtGST_Shippto.Text = dr["GST_ShippTo"].ToString();
                    txtState_shippto.Text = dr["State_ShippTo"].ToString();
                    txtStateCode_shippto.Text = dr["StateCode_ShippTo"].ToString();

                    txtQty.Text = dr["Tot_Qty"].ToString();
                    txtTAmt_BeforTax.Text = dr["Tot_AmtBTax"].ToString();
                    txtAmt_CGST.Text = dr["Tot_CGSTAmt"].ToString();
                    txtAmt_SGST.Text = dr["Tot_SGSTAmt"].ToString();
                    txtAmt_IGST.Text = dr["Tot_IGSTAmt"].ToString();
                    txtTaxAmt_GST.Text = dr["Tot_TaxAmtGST"].ToString();
                    txtTAmt_AfterTax.Text = dr["Tot_AmtAfterTax"].ToString();

                    txtTotalValue.Text = dr["TotalValue"].ToString();
                    txtcartage.Text = dr["cartage"].ToString();

                    txtroundoff.Text = dr["RoundOff"].ToString();
                    txtrem.Text = dr["Remarks"].ToString();


                    //TotalValue,RoundOff
                    txtwords.Text = dr["amtword"].ToString();

                    if (dr["igst"].ToString() == "y")
                        check_IGST.Checked = true;
                    else
                        check_IGST.Checked = false;



                }
                dr.Close();
            #endregion
                //------------------------------------------------------------------
                string[] row;
                dgv.Rows.Clear();

                cmd.CommandText = "SELECT ProductName,HSN,UOM,Qty,Rate,Amount,LessDis,TaxableValue,CGST_Rate,CGST_Amt," +
                "SGST_Rate,SGST_Amt,IGST_Rate,IGST_Amt,Total FROM SaleDet_S  where InvoiceNo=" + txtInvNo.Text + "";
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    row = new string[] { dr["ProductName"].ToString(), dr["HSN"].ToString(), dr["UOM"].ToString(), dr["Qty"].ToString(), dr["Rate"].ToString(), dr["amount"].ToString(), dr["LessDis"].ToString(), dr["TaxableValue"].ToString(), dr["CGST_Rate"].ToString(), dr["CGST_Amt"].ToString(), dr["SGST_Rate"].ToString(), dr["SGST_Amt"].ToString(), dr["IGST_Rate"].ToString(), dr["IGST_Amt"].ToString(), dr["Total"].ToString() };
                    dgv.Rows.Add(row);
                }
                dr.Close();
            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.Message);
            }

        }
        private void txtInvNo_Leave(object sender, EventArgs e)
        {
            search_data(); 
        }
        public void total()
        {
            try
            {

            double qty = 0;
            double CGST = 0;
            double SGST = 0;
            double IGST = 0;
            double amtbtax = 0;
            double amtAftax = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[14].Value != null)
                {
                    if (Convert.ToDouble(row.Cells[14].Value.ToString()) > 0)
                    {
                        qty = qty + Convert.ToDouble(row.Cells[3].Value.ToString());
                        CGST = CGST + Convert.ToDouble(row.Cells[9].Value.ToString());
                        SGST = SGST + Convert.ToDouble(row.Cells[11].Value.ToString());
                        IGST = IGST + Convert.ToDouble(row.Cells[13].Value.ToString());
                        amtbtax = amtbtax + Convert.ToDouble(row.Cells[7].Value.ToString());
                        amtAftax = amtAftax + Convert.ToDouble(row.Cells[14].Value.ToString());
                    }
                }
            }

            txtQty.Text = Math.Round(qty, 3).ToString();
            txtAmt_CGST.Text = Math.Round(CGST, 2).ToString();
            txtAmt_SGST.Text = Math.Round(SGST, 2).ToString();
            txtAmt_IGST.Text = Math.Round(IGST, 2).ToString();
            txtTAmt_BeforTax.Text = Math.Round(amtbtax, 2).ToString();
            txtTaxAmt_GST.Text = (Convert.ToDouble(txtAmt_CGST.Text) + Convert.ToDouble(txtAmt_SGST.Text) + Convert.ToDouble(txtAmt_IGST.Text)).ToString();


            
            double amtNet = 0;
            double decValue = 0;
            double cartage_ = 0;

            txtTotalValue.Text = Math.Round(Convert.ToDouble(txtTAmt_BeforTax.Text) + Convert.ToDouble(txtTaxAmt_GST.Text), 2).ToString();
            
            if (txtcartage.Text != "")
                cartage_ = Math.Round(Convert.ToDouble(txtcartage.Text), 0);
            else
                txtcartage.Text = "0";

            txtroundoff.Text = Math.Round(Convert.ToDouble(txtTAmt_BeforTax.Text) + Convert.ToDouble(txtTaxAmt_GST.Text), 2).ToString();
            amtNet = Convert.ToDouble(txtroundoff.Text.ToString());
            int v1 =(int)Math.Round(amtNet);
            var v2= Math.Round((amtNet -v1),2);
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

            
            if (v2.ToString() =="")
                txtTAmt_AfterTax.Text = amtNet.ToString() ;
            else
                txtTAmt_AfterTax.Text = (amtNet + decValue + cartage_).ToString();

            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.Message);
            }

        }
        private void dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            #region calc


            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();

            try
            {

                var rate_ = "0";
                var wt_ = "0";

                double amt_ = 0;
                double taxableamt_ = 0;
                double ttax_ = 0;

                var index = e.RowIndex;
                //'-------------------------------------------------
                cmd.CommandText = "SELECT Unit,rate,hsncode FROM ItemMaster WHERE ItemName = '" + dgv.Rows[index].Cells[0].Value + "'";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    if (dr["hsncode"].ToString() !="")
                    dgv.Rows[index].Cells[1].Value = dr["hsncode"].ToString();
                    if (dr["unit"].ToString()  != null)
                    dgv.Rows[index].Cells[2].Value = dr["unit"].ToString();
                    //dgv.Rows[index].Cells[4].Value = dr["rate"].ToString();

                }
                dr.Close();

                //'-------------------------------------------------

                
                if (dgv.Rows[index].Cells[3].Value != null)
                    wt_ = dgv.Rows[index].Cells[3].Value.ToString();

                if (dgv.Rows[index].Cells[4].Value != null)
                    rate_ = dgv.Rows[index].Cells[4].Value.ToString();

                amt_ = Convert.ToDouble(wt_) * Convert.ToDouble(rate_);
                dgv.Rows[index].Cells[5].Value = amt_;
                dgv.Rows[index].Cells[7].Value = amt_ - Convert.ToDouble(dgv.Rows[index].Cells[6].Value);
                taxableamt_ = Convert.ToDouble(dgv.Rows[index].Cells[7].Value);

                if (check_IGST.Checked == false)
                {
                    dgv.Rows[index].Cells[8].Value = GlobalCls.CGST;
                    dgv.Rows[index].Cells[9].Value = Math.Round(taxableamt_ * Convert.ToDouble(GlobalCls.CGST) / 100, 2);

                    dgv.Rows[index].Cells[10].Value = GlobalCls.SGST;
                    dgv.Rows[index].Cells[11].Value = Math.Round(taxableamt_ * Convert.ToDouble(GlobalCls.SGST) / 100, 2);

                    dgv.Rows[index].Cells[12].Value = 0;
                    dgv.Rows[index].Cells[13].Value = 0;

                    ttax_ = (Convert.ToDouble(dgv.Rows[index].Cells[9].Value) + Convert.ToDouble(dgv.Rows[index].Cells[11].Value));

                    dgv.Rows[index].Cells[14].Value = Math.Round((taxableamt_ + ttax_), 2);

                }
                else
                {

                    dgv.Rows[index].Cells[8].Value = 0;
                    dgv.Rows[index].Cells[9].Value = 0;

                    dgv.Rows[index].Cells[10].Value = 0;
                    dgv.Rows[index].Cells[11].Value = 0;


                    dgv.Rows[index].Cells[12].Value = GlobalCls.IGST;
                    dgv.Rows[index].Cells[13].Value = Math.Round(taxableamt_ * Convert.ToDouble(GlobalCls.IGST) / 100, 2);

                    ttax_ = Convert.ToDouble(dgv.Rows[index].Cells[13].Value);

                    dgv.Rows[index].Cells[14].Value = Math.Round(taxableamt_ + ttax_, 2);
                }
                total();


            }
            catch (Exception e1)
            {
                MessageBox.Show("" + e1.Message);
            }

            #endregion
            if (dgv.ColumnCount - 1 == e.ColumnIndex)
            {
                SendKeys.Send("{home}");
            }
            else
            {
                SendKeys.Send("{up}");
                SendKeys.Send("{right}");
            }

        }
        private void dgv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
                dgv.Rows.RemoveAt(dgv.CurrentRow.Index);
            
            if (e.KeyCode == Keys.Enter)
            {
                if (dgv.ColumnCount - 1 == dgv.CurrentCell.ColumnIndex)
                {
                    SendKeys.Send("{home}");
                }
                else
                {
                    SendKeys.Send("{up}");
                    SendKeys.Send("{right}");
                }
            }
        }
        private void txtInvNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtInvDate.Focus();
            if (e.KeyCode == Keys.F2)
            {

                e.Handled = true;
                this.txtInvNo.Focus();
                feerecpt_searching d = new feerecpt_searching("sale_s");
                d.FormClosed += new FormClosedEventHandler(o_FormClosed);
                d.ShowDialog(this);
            }
        
        }
        private void txtInvDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");
        }
        private void txtName_Shippto_Leave(object sender, EventArgs e)
        {
            #region searchData
            try
            {
                var con = InitializeDb.StartConnection();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT * FROM Party_Qry WHERE name = '" + txtName_Shippto.Text.ToString() + "'";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtStateCode_shippto.Text = dr["stcode"].ToString();
                    txtState_shippto.Text = dr["states"].ToString();
                    txtGST_Shippto.Text = dr["gst"].ToString();
                    txtAddress_Shippto.Text = dr["address"].ToString() + ", " + dr["city"].ToString(); ;

                    dr.Close();
                }
            }
            catch (Exception ex1)
            { MessageBox.Show(ex1.Message); }

            #endregion
        }
        private void txtName_billto_Leave(object sender, EventArgs e)
        {
            #region searchData
            try
            {
                var con = InitializeDb.StartConnection();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT * FROM Party_Qry WHERE name = '" + txtName_billto.Text.ToString() + "'";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtStateCode_billto.Text = dr["stcode"].ToString();
                    txtState_billto.Text = dr["states"].ToString();
                    txtGST_billto.Text = dr["gst"].ToString();
                    txtAddress_billto.Text = dr["address"].ToString() + ", " + dr["city"].ToString(); ;
                    txtpan.Text = dr["pan"].ToString();
         
                    dr.Close();
                }
            }
            catch (Exception ex1)
            { MessageBox.Show(ex1.Message); }

            #endregion
        }
        private void txtState_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");
        }
        private void txtTransMode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void txtVehicle_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void txtDateSupply_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void txtPlaceofSupply_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void txtName_billto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void txtName_Shippto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");
        }
        public void clearf()
        {
            txtState.Text = "UTTAR PRADESH";
            txtStateCode.Text = "09";
            txtCity.Text = "";
            txtTransMode.Text = "";
            txtVehicle.Text = "";
            txtDateSupply.Text = "";
            txtPlaceofSupply.Text = "";

            txtName_billto.Text = "";
            txtAddress_billto.Text = "";
            txtGST_billto.Text = "";
            txtState_billto.Text = "";
            txtStateCode_billto.Text = "";

            txtName_Shippto.Text = "";
            txtAddress_Shippto.Text = "";
            txtGST_Shippto.Text = "";
            txtState_shippto.Text = "";
            txtStateCode_shippto.Text = "";

            txtQty.Text = "";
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

            dgv.Rows.Clear();
            //addCombo();
            txtInvDate.Focus();
        }
        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                cmd.CommandText = "delete from sale_S where InvoiceNo=" + txtInvNo.Text  + "";
                cmd.ExecuteNonQuery();

                cmd.CommandText = "delete from SaleDet_S where InvoiceNo=" + txtInvNo.Text + "";
                cmd.ExecuteNonQuery();
                clearf(); 
            }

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
    private void frmSaleS_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
            filllist();
    }
    private void cmdAllPrint_Click(object sender, EventArgs e)
    {
        CR_show cr = new CR_show();
        cr.case_condtion = "sinv";
        cr.invType_sub = "invAll";
        cr.where_condtion = txtInvNo.Text.ToString();
        cr.invType = cboinvtype.Text.ToString();
        if (txtInvNo.Text != "")
        {
            Cursor.Current = Cursors.WaitCursor;
            cr.Show();
            Cursor.Current = Cursors.Default;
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
    private void txtcartage_Leave(object sender, EventArgs e)
    {
        total(); 
    }
    private void txtInvDate_Leave(object sender, EventArgs e)
    {
        txtDateSupply.Text = txtInvDate.Value.ToString();
    }
    private void txtroundoff_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
            total(); 

    }
    private void checkPV1_CheckedChanged(object sender, EventArgs e)
    {

    }
    private void dgv_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (dgv.CurrentCell.ColumnIndex == 0)
        {
            ComboBox combo = e.Control as ComboBox;

            if (combo == null)
                return;
            combo.DropDownStyle = ComboBoxStyle.DropDown;
        }
    }

}
}

