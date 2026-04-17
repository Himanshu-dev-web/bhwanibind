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
    public partial class frmRefund : Form
    {
        OleDbCommand cmd;
        public frmRefund()
        {
            InitializeComponent();
            addCombo();
            SetParty(cmd);
            clearfld();
        }
        private void clearfld()
        {
            var i = maxValues();
            txtInvNo.Text = i.ToString();
            SetParty(cmd);
            txtVDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtpName.Text = "";
            txtGST_billto.Text = "";
            txtAddress_billto.Text = "";
            txtState_billto.Text = "";
            txtStateCode_billto.Text = "";
            txtRNo.Text = "";
            cboReverseCh.Text = "No";
            dgv.Rows.Clear();

            txtTAmt_BeforTax.Text = "";
            txtAmt_CGST.Text = "";
            txtAmt_SGST.Text = "";
            txtAmt_IGST.Text = "";
            txtTaxAmt_GST.Text = "";
            txtTAmt_AfterTax.Text = "";

            txtwords.Text = "";

            txtTotalValue.Text = "";
            txtroundoff.Text = "";
    

            txtpName.Focus(); 
 
 
        }
        private void addCombo()
        {
            #region fillcombo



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
            col3.HeaderText = "Tax.Value";
            col3.Name = "Tax.Value";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col3 });

            var col5 = new DataGridViewTextBoxColumn();
            col5.HeaderText = "CGST:Rate";
            col5.Name = "CGST:Rate";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col5 });

            var col6 = new DataGridViewTextBoxColumn();
            col6.HeaderText = "CGST:Amt";
            col6.Name = "CGST:Amt";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col6 });


            var col7 = new DataGridViewTextBoxColumn();
            col7.HeaderText = "SGST:Rate";
            col7.Name = "SGST:Rate";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col7 });

            var col8 = new DataGridViewTextBoxColumn();
            col8.HeaderText = "SGST:Amt";
            col8.Name = "SGST:Amt";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col8 });


            var col9 = new DataGridViewTextBoxColumn();
            col9.HeaderText = "IGST:Rate";
            col9.Name = "IGST:Rate";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col9 });

            var col10 = new DataGridViewTextBoxColumn();
            col10.HeaderText = "IGST:Amt";
            col10.Name = "IGST:Amt";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col10 });

            var col11 = new DataGridViewTextBoxColumn();
            col11.HeaderText = "Amount Refunded(Rs.)";
            col11.Name = "Amount Refunded(Rs.)";
            dgv.Columns.AddRange(new DataGridViewColumn[] { col11 });



            dgv.Columns[0].Width = 180;
            dgv.Columns[1].Width = 60;
            dgv.Columns[2].Width = 60;
            dgv.Columns[3].Width = 65;
            dgv.Columns[4].Width = 75;
            dgv.Columns[5].Width = 75;
            dgv.Columns[6].Width = 75;
            dgv.Columns[7].Width = 75;
            dgv.Columns[8].Width = 75;
            dgv.Columns[9].Width = 90;
            

            #endregion
        }
        private void search_data()
        {
            #region searchData
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();

            try
            {

                cmd.CommandText = "select InvoiceNo,InvoiceDate,PName," +
                            "PAddress,GSTIN,PAN,State_,State_code,ReverseCh,AgainstRNo," +
                            "Tot_AmtBTax,Tot_CGSTAmt,Tot_SGSTAmt," +
                            "Tot_IGSTAmt,Tot_TaxAmtGST,Tot_AmtAfterTax,igst,amtword,TotalValue,RoundOff from RefundVoucher WHERE InvoiceNo = " + txtInvNo.Text + "";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {

                    txtInvNo.Text = dr["InvoiceNo"].ToString();
                    txtVDate.Text = dr["InvoiceDate"].ToString();

                    cboReverseCh.Text = dr["ReverseCh"].ToString(); 
                    txtRNo.Text = dr["AgainstRNo"].ToString();  

                    txtpName.Text = dr["PName"].ToString();
                    txtAddress_billto.Text = dr["PAddress"].ToString();
                    txtGST_billto.Text = dr["GSTIN"].ToString();
                    txtpan.Text = dr["pan"].ToString();
                    txtState_billto.Text = dr["State_"].ToString();
                    txtStateCode_billto.Text = dr["State_code"].ToString();
                    
                    txtTAmt_BeforTax.Text = dr["Tot_AmtBTax"].ToString();
                    txtAmt_CGST.Text = dr["Tot_CGSTAmt"].ToString();
                    txtAmt_SGST.Text = dr["Tot_SGSTAmt"].ToString();
                    txtAmt_IGST.Text = dr["Tot_IGSTAmt"].ToString();
                    txtTaxAmt_GST.Text = dr["Tot_TaxAmtGST"].ToString();
                    txtTAmt_AfterTax.Text = dr["Tot_AmtAfterTax"].ToString();
                    txtwords.Text = dr["amtword"].ToString();

                    txtTotalValue.Text = dr["TotalValue"].ToString();
                   
                    txtroundoff.Text = dr["RoundOff"].ToString();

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


                cmd.CommandText = "SELECT ProductName,HSN,TaxableValue,CGST_Rate,CGST_Amt," +
                "SGST_Rate,SGST_Amt,IGST_Rate,IGST_Amt,Total FROM RefundVoucherD  where InvoiceNo=" + txtInvNo.Text + "";
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    row = new string[] { dr["ProductName"].ToString(), dr["HSN"].ToString(),  dr["TaxableValue"].ToString(), dr["CGST_Rate"].ToString(), dr["CGST_Amt"].ToString(), dr["SGST_Rate"].ToString(), dr["SGST_Amt"].ToString(), dr["IGST_Rate"].ToString(), dr["IGST_Amt"].ToString(), dr["Total"].ToString() };
                    dgv.Rows.Add(row);
                }
                dr.Close();
            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.Message);
            }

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

            txtpName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtpName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtpName.AutoCompleteCustomSource = autocomp;



        }
        public int maxValues()
        {
            int x1 = 1;
            var con = InitializeDb.StartConnection();
            cmd = new OleDbCommand("select max(InvoiceNo) from RefundVoucher", con);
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
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
        private void cmdRef_Click(object sender, EventArgs e)
        {
            clearfld();
        }
        private void txtpName_Leave(object sender, EventArgs e)
        {
            #region searchData
            try
            {
                var con = InitializeDb.StartConnection();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT * FROM Party_Qry WHERE name = '" + txtpName.Text.ToString() + "'";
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
        private void txtpName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");
        }
        private void txtAddress_billto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void txtGST_billto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void txtpan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void txtState_billto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void txtStateCode_billto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void cboReverseCh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void txtInvNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void txtVDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }
        private void txtRNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");

        }

        private void dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            #region calc
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();

            try
            {

               
                double amt_ = 0;
                double taxableamt_ = 0;
                double ttax_ = 0;

                var index = e.RowIndex;
                //'-------------------------------------------------
                cmd.CommandText = "SELECT Unit,rate,hsncode FROM ItemMaster WHERE ItemName = '" + dgv.Rows[index].Cells[0].Value + "'";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    dgv.Rows[index].Cells[1].Value = dr["hsncode"].ToString();
                    dgv.Rows[index].Cells[2].Value = dr["unit"].ToString();
                    dgv.Rows[index].Cells[4].Value = dr["rate"].ToString();

                }
                dr.Close();

                //'-------------------------------------------------

                
                if (dgv.Rows[index].Cells[2].Value != null)
                    amt_ = Convert.ToDouble(dgv.Rows[index].Cells[2].Value);
                
                
                
                if (check_IGST.Checked == false)
                {
                    dgv.Rows[index].Cells[3].Value = GlobalCls.CGST;
                    dgv.Rows[index].Cells[4].Value = Math.Round(amt_ * Convert.ToDouble(GlobalCls.CGST) / 100, 2);

                    dgv.Rows[index].Cells[5].Value = GlobalCls.SGST;
                    dgv.Rows[index].Cells[6].Value = Math.Round(amt_ * Convert.ToDouble(GlobalCls.SGST) / 100, 2);

                    dgv.Rows[index].Cells[7].Value = 0;
                    dgv.Rows[index].Cells[8].Value = 0;

                    ttax_ = (Convert.ToDouble(dgv.Rows[index].Cells[4].Value) + Convert.ToDouble(dgv.Rows[index].Cells[6].Value));

                    dgv.Rows[index].Cells[9].Value = Math.Round((amt_ + ttax_), 2);

                }
                else
                {

                    dgv.Rows[index].Cells[3].Value = 0;
                    dgv.Rows[index].Cells[4].Value = 0;

                    dgv.Rows[index].Cells[5].Value = 0;
                    dgv.Rows[index].Cells[6].Value = 0;


                    dgv.Rows[index].Cells[7].Value = GlobalCls.IGST;
                    dgv.Rows[index].Cells[8].Value = Math.Round(amt_ * Convert.ToDouble(GlobalCls.IGST) / 100, 2);

                    ttax_ = Convert.ToDouble(dgv.Rows[index].Cells[8].Value);

                    dgv.Rows[index].Cells[9].Value = Math.Round(taxableamt_ + ttax_, 2);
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

        public void total()
        {

            try
            {

                //double qty = 0;
                double CGST = 0;
                double SGST = 0;
                double IGST = 0;
                double amtbtax = 0;
                double amtAftax = 0;

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.Cells[9].Value != null)
                    {
                        if (Convert.ToDouble(row.Cells[9].Value.ToString()) > 0)
                        {
                            CGST = CGST + Convert.ToDouble(row.Cells[3].Value.ToString());
                            SGST = SGST + Convert.ToDouble(row.Cells[5].Value.ToString());
                            IGST = IGST + Convert.ToDouble(row.Cells[7].Value.ToString());
                            amtbtax = amtbtax + Convert.ToDouble(row.Cells[2].Value.ToString());
                            amtAftax = amtAftax + Convert.ToDouble(row.Cells[9].Value.ToString());
                        }
                    }
                }

                txtAmt_CGST.Text = Math.Round(CGST, 2).ToString();
                txtAmt_SGST.Text = Math.Round(SGST, 2).ToString();
                txtAmt_IGST.Text = Math.Round(IGST, 2).ToString();
                txtTAmt_BeforTax.Text = Math.Round(amtbtax, 2).ToString();
                txtTaxAmt_GST.Text = (Convert.ToDouble(txtAmt_CGST.Text) + Convert.ToDouble(txtAmt_SGST.Text) + Convert.ToDouble(txtAmt_IGST.Text)).ToString();


                double amtNet = 0;
                double decValue = 0;
                double cartage_ = 0;


                txtTotalValue.Text = Math.Round(Convert.ToDouble(txtTAmt_BeforTax.Text) + Convert.ToDouble(txtTaxAmt_GST.Text), 2).ToString();

                txtroundoff.Text = Math.Round(Convert.ToDouble(txtTAmt_BeforTax.Text) + Convert.ToDouble(txtTaxAmt_GST.Text), 2).ToString();

                //txtcartage.Text = cartage_.ToString();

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
                    txtTAmt_AfterTax.Text = (amtNet + cartage_).ToString();
                else
                    txtTAmt_AfterTax.Text = (amtNet + decValue + cartage_).ToString();

            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.Message);
            }


        }
        private void dgv_KeyDown(object sender, KeyEventArgs e)
        {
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
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {


            var w_ = InitializeDb.toword(Convert.ToDouble(txtTAmt_AfterTax.Text));
            txtwords.Text = w_;

            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();
            # region validate
            if (txtpName.Text.ToString() == "")
            {
                MessageBox.Show("Enter Receiver Name.....");
                txtpName.Focus();
                return;
            }

            #endregion validDate


            # region billAdd
            DateTime billdt;

            billdt = Convert.ToDateTime(txtVDate.Text);
            var billdate = billdt.ToString("dd/MM/yyyy");
            var igst = "n";
            if (check_IGST.Checked == true)
                igst = "y";
                
          
            if (txtTAmt_BeforTax.Text == "") txtTAmt_BeforTax.Text = "0";
            if (txtAmt_CGST.Text == "") txtAmt_CGST.Text = "0";
            if (txtAmt_SGST.Text == "") txtAmt_SGST.Text = "0";
            if (txtAmt_IGST.Text == "") txtAmt_IGST.Text = "0";
            if (txtTaxAmt_GST.Text == "") txtTaxAmt_GST.Text = "0";
            if (txtTAmt_AfterTax.Text == "") txtTAmt_AfterTax.Text = "0";


            cmd.CommandText = "SELECT COUNT(*) FROM RefundVoucher WHERE InvoiceNo = " + txtInvNo.Text + "";
            if ((int)cmd.ExecuteScalar() >= 0)
            {
                cmd.CommandText = "delete from RefundVoucher WHERE InvoiceNo = " + txtInvNo.Text + "";
                cmd.ExecuteScalar();
                cmd.CommandText = "delete from RefundVoucherD WHERE InvoiceNo = " + txtInvNo.Text + "";
                cmd.ExecuteScalar();

            }


            cmd.CommandText = "INSERT INTO RefundVoucher(InvoiceNo,InvoiceDate,pname," +
                "PAddress,GSTIN,PAN,State_,State_Code," +
                "ReverseCh,AgainstRNo,Tot_AmtBTax,Tot_CGSTAmt,Tot_SGSTAmt," +
                "Tot_IGSTAmt,Tot_TaxAmtGST,Tot_AmtAfterTax,amtword,TotalValue,RoundOff,cgst_per,sgst_per,igst_per,igst" +
                ") VALUES('" +
                txtInvNo.Text + "', '" + billdate +
                "','" + txtpName.Text + "', '" + txtAddress_billto.Text + "','" + txtGST_billto.Text.ToUpper()  +
                "','" + txtpan.Text + "', '" + txtState_billto.Text + "','" + txtStateCode_billto.Text +
                "','" + cboReverseCh.Text + "', '" + txtRNo.Text + 
                "', " + txtTAmt_BeforTax.Text + "," + txtAmt_CGST.Text +
                "," + txtAmt_SGST.Text + ", " + txtAmt_IGST.Text + "," + txtTaxAmt_GST.Text + "," + txtTAmt_AfterTax.Text +
                ",'" + txtwords.Text + "'," + txtTotalValue.Text + "," + txtroundoff.Text + "," + GlobalCls.CGST + "," + GlobalCls.SGST + "," + GlobalCls.IGST + ",'" + igst + "')";
            cmd.ExecuteNonQuery();


            //================================================================

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[9].Value != null)
                {
                    if (row.Cells[1].Value == null)
                        row.Cells[1].Value = "-";

                    if (row.Cells[6].Value == null)
                        row.Cells[6].Value = "0";


                    cmd.CommandText = "insert into RefundVoucherD(InvoiceNo,ProductName,HSN," +
                        "TaxableValue,CGST_Rate,CGST_Amt,SGST_Rate,SGST_Amt,IGST_Rate,IGST_Amt,Total) " +
                        " values(" + txtInvNo.Text +
                        ",'" + row.Cells[0].Value.ToString() + "','" + row.Cells[1].Value.ToString() +
                        "'," + row.Cells[2].Value.ToString() + "," + row.Cells[3].Value.ToString() +
                        "," + row.Cells[4].Value.ToString() + "," + row.Cells[5].Value.ToString() +
                        "," + row.Cells[6].Value.ToString() + "," + row.Cells[7].Value.ToString() +
                        "," + row.Cells[8].Value.ToString() + "," + row.Cells[9].Value.ToString() + ")";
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
        private void txtInvNo_Leave(object sender, EventArgs e)
        {
            search_data(); 
        }
        private void cmdPrint_Click(object sender, EventArgs e)
        {
            CR_show cr = new CR_show();
            cr.case_condtion = "refundv";
            cr.where_condtion = txtInvNo.Text.ToString();
            //cr.invType = cboinvtype.Text.ToString();
            if (txtInvNo.Text != "")
            {
                Cursor.Current = Cursors.WaitCursor;
                cr.Show();
                Cursor.Current = Cursors.Default;
            }
        }

       
    }
}
