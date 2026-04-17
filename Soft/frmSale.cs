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
    public partial class frmSale : Form
    {
        OleDbCommand cmd;

        public frmSale()
        {
            InitializeComponent();

            txtInvDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtDateSupply.Text = DateTime.Now.ToString("dd/MM/yyyy");

            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT BillDet FROM setup1";
            var rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                lblBillDt.Text = rdr.GetString(0);
            }

            rdr.Close();
            //=================================

            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT InvoiceNo FROM order_ ORDER BY InvoiceNo";

            rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                cboOrder.Items.Add(rdr["InvoiceNo"].ToString());
            }
            rdr.Close();

            //================================================ 
            addCombo();
            filllist();
            //================================================ 
            txtTAXName1.Text = GlobalCls.CGSTTax1;
            txtTAXName2.Text = GlobalCls.SGSTTax2;
            txtTAXName3.Text = GlobalCls.IGSTTax2;

            addTax();

            //================================================ 
            if (GlobalCls._username.ToLower() == "admin")
                cmdDelete.Visible = true;
            if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                TAX3.Checked = true;
            else
                TAX3.Checked = false;

            var i = maxValues();
            txtInvNo.Text = i.ToString();
            txtInvDate.Focus();

            addTrans();

            foreach (Control item in this.Controls)
            {
                item.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
            }
        }
        void addTrans()
        {
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT Name FROM Transport ORDER BY Name";
            var rdr = cmd.ExecuteReader();
            //cboTarifinst.Items.Clear();
            while (rdr.Read())
            {
                //  cboTarifinst.Items.Add(rdr.GetString(0));
                txtTransMode.Items.Add(rdr.GetString(0));
            }
            rdr.Close();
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
        private void addCombo()
        {
            #region fillcombo
            try
            {
                DataGridViewComboBoxColumn dgvCmb = new DataGridViewComboBoxColumn();
                DataGrid d = new DataGrid();
                dgvCmb.HeaderText = "Name of Product";

                var con = InitializeDb.StartConnection();
                cmd = con.CreateCommand();
                cmd.CommandText = "SELECT ItemName FROM ItemMaster ORDER BY ItemName";
                ////-----------------------
                //string qryGetCategory = "SELECT ItemName FROM ItemMaster ORDER BY ItemName";
                ////=======================
                //OleDbDataAdapter daCat = new OleDbDataAdapter(qryGetCategory, con);
                //DataTable dtCat = new DataTable();
                //daCat.Fill(dtCat);



                //dgvCmb.DataSource = dtCat;
                //dgvCmb.Name = "Column name";
                //dgvCmb.ValueMember = "Value of member";
                //dgvCmb.DisplayMember = "Member to be show";
                ////dgvCmb.DropDownStyle = ComboBoxStyle.DropDown;
                ////dgvCmb.Columns.Add(dgvCmb);
                ////=========================


                List<string> src = new List<string>();
                var rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    dgvCmb.Items.Add(rdr.GetString(0));
                    //src.Add(rdr.GetString(0));
                }
                rdr.Close();




                //-----------------------------------------------



                //dgvCmb.Name = "ProductName";
                //dgv.Columns.Add(dgvCmb);

                var col1 = new DataGridViewTextBoxColumn();
                col1.HeaderText = "ProductName";
                col1.Name = "ProductName";
                dgv.Columns.AddRange(new DataGridViewColumn[] { col1 });


                var col2 = new DataGridViewTextBoxColumn();
                col2.HeaderText = "Size";
                col2.Name = "Size";
                dgv.Columns.AddRange(new DataGridViewColumn[] { col2 });


                var col3 = new DataGridViewTextBoxColumn();
                col3.HeaderText = "HSN ACS";
                col3.Name = "HSN";
                dgv.Columns.AddRange(new DataGridViewColumn[] { col3 });



                var col4 = new DataGridViewTextBoxColumn();
                col4.HeaderText = "UOM";
                col4.Name = "UOM";
                dgv.Columns.AddRange(new DataGridViewColumn[] { col4 });

                var col5 = new DataGridViewTextBoxColumn();
                col5.HeaderText = "Wt./Qty";
                col5.Name = "Wt./Qty";
                dgv.Columns.AddRange(new DataGridViewColumn[] { col5 });

                var col6 = new DataGridViewTextBoxColumn();
                col6.HeaderText = "Rate";
                col6.Name = "Rate";
                dgv.Columns.AddRange(new DataGridViewColumn[] { col6 });

                var col7 = new DataGridViewTextBoxColumn();
                col7.HeaderText = "Amt";
                col7.Name = "Amt";

                dgv.Columns.AddRange(new DataGridViewColumn[] { col7 });



                //'''No Effect

                var col8 = new DataGridViewTextBoxColumn();
                col8.HeaderText = "Tax.Value";
                col8.Name = "Tax.Value";
                dgv.Columns.AddRange(new DataGridViewColumn[] { col8 });
                col8.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                col8.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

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
                col14.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                col14.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;


                var col15 = new DataGridViewTextBoxColumn();
                col15.HeaderText = "Total";
                col15.Name = "Total";
                dgv.Columns.AddRange(new DataGridViewColumn[] { col15 });
                col15.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                col15.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;



                dgv.Columns[0].Width = 470;
                dgv.Columns[1].Width = 0;
                dgv.Columns[1].Visible = false;
                dgv.Columns[2].Width = 150;
                dgv.Columns[3].Width = 150;
                dgv.Columns[4].Width = 150;
                dgv.Columns[5].Width = 150;
                dgv.Columns[6].Width = 0;
                dgv.Columns[6].Visible = false;
                dgv.Columns[7].Width = 150;
                dgv.Columns[8].Width = 150;
                dgv.Columns[9].Width = 150;
                dgv.Columns[10].Width = 100;
                dgv.Columns[11].Width = 100;
                dgv.Columns[12].Width = 100;
                dgv.Columns[13].Width = 100;
                dgv.Columns[14].Width = 100;

                //dgv.Columns[0].ReadOnly = true;
                dgv.Columns[1].ReadOnly = true;
                dgv.Columns[2].ReadOnly = true;
                dgv.Columns[3].ReadOnly = true;



                for (var j = 8; j <= 14; j++)
                {
                    dgv.Columns[j].Visible = false;
                }




            }
            catch { }

            #endregion
        }
        public void SetParty(OleDbCommand cmd)
        {
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT name FROM Customer where Customer_Supplier='c' ORDER BY name";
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
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtState_Leave(object sender, EventArgs e)
        {
            #region searchData
            try
            {
                var con = InitializeDb.StartConnection();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT * FROM City WHERE states = '" + txtState.Text.ToString() + "'";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtStateCode.Text = dr["stcode"].ToString();
                    txtCity.Text = dr["city"].ToString();
                    dr.Close();
                }
            }
            catch (Exception ex1)
            { MessageBox.Show(ex1.Message); }

            #endregion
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
        private void txtInvNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtInvDate.Focus();
     
        }
        private void txtInvDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");
        }
        private void txtState_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtState.Text != "")
                    SendKeys.Send("{tab}");
            }
        }
        private void txtTransMode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.txtVehicle.Focus();
            }
        }
        private void txtVehicle_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.txtName_billto.Focus();
            }
        }
        private void txtDateSupply_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");
        }
        private void txtName_billto_Leave(object sender, EventArgs e)
        {
            #region searchData
            try
            {
                var con = InitializeDb.StartConnection();
                var cmd = con.CreateCommand();

                cmd.CommandText = "SELECT Name,Address,City as address2,address3,GST,[State],PAN,STCode FROM Customer where name = '" + txtName_billto.Text.ToString() + "'";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtStateCode_billto.Text = dr["stcode"].ToString();
                    txtState_billto.Text = dr["state"].ToString();
                    txtGST_billto.Text = dr["gst"].ToString();
                    txtAddress_billto.Text = dr["address"].ToString();
                    txtAddress2_billto.Text = dr["address2"].ToString();
                    txtAddress3_billto.Text = dr["address3"].ToString();
                    txtpan.Text = dr["pan"].ToString();



                    if (txtStateCode_billto.Text == "09")
                        TAX3.Checked = false;
                    else
                        TAX3.Checked = true;

                    txtName_Shippto.Text = txtName_billto.Text.ToString();
                    txtStateCode_shippto.Text = dr["stcode"].ToString();
                    txtState_shippto.Text = dr["state"].ToString();
                    txtGST_Shippto.Text = dr["gst"].ToString();
                    txtAddress_Shippto.Text = dr["address"].ToString();
                    txtAddress2_Shippto.Text = dr["address2"].ToString();
                    txtAddress3_Shippto.Text = dr["address3"].ToString();
                    txtPaN_Shippto.Text = dr["pan"].ToString();


                    dr.Close();
                }
            }
            catch (Exception ex1)
            { MessageBox.Show(ex1.Message); }

            #endregion
        }
        private void txtName_Shippto_Leave(object sender, EventArgs e)
        {
            #region searchData
            try
            {
                var con = InitializeDb.StartConnection();
                var cmd = con.CreateCommand();
                //'cmd.CommandText = "SELECT * FROM Party_Qry WHERE name = '" + txtName_Shippto.Text.ToString() + "'";
                cmd.CommandText = "SELECT Name,Address,City as address2,address3,GST,[State],PAN,STCode FROM Customer where name = '" + txtName_Shippto.Text.ToString() + "'";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtStateCode_shippto.Text = dr["stcode"].ToString();
                    txtState_shippto.Text = dr["state"].ToString();
                    txtGST_Shippto.Text = dr["gst"].ToString();
                    txtAddress_Shippto.Text = dr["address"].ToString();
                    txtAddress2_Shippto.Text = dr["address2"].ToString();
                    txtAddress3_Shippto.Text = dr["address3"].ToString();

                    dr.Close();
                }
            }
            catch (Exception ex1)
            { MessageBox.Show(ex1.Message); }

            #endregion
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
        void Search_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (GlobalCls._variable1 != "")
            {
                DataGridViewRow selectedRow = new DataGridViewRow();
                var index = dgv.SelectedCells[0].OwningRow.Index;
                var clname = dgv.Columns[dgv.CurrentCell.ColumnIndex].Index;
                int i = dgv.CurrentCell.ColumnIndex;
                int j = dgv.CurrentRow.Index - 1;

                //update persion wise===========================================================
                dgv.Rows[index].Cells[0].Value = GlobalCls._variable1;
                dgv.Rows[index].Cells[1].Value = "-";
                dgv.Rows[index].Cells[5].Value = GlobalCls._variable3;
                dgv.Rows[index].Cells[3].Value = GlobalCls._variable2;
                dgv.Rows[index].Cells[2].Value = GlobalCls._variable4;



                GlobalCls._variable1 = "";
                GlobalCls._variable2 = "";
                GlobalCls._variable3 = "";
                GlobalCls._variable4 = "";

            }
        }
        private void fillitem(AutoCompleteStringCollection data, string bookcode)
        {
            #region fillcombo

            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            List<string> src = new List<string>();

          //  if (bookcode == "bookcode")
           //     cmd.CommandText = "SELECT BookCode FROM ItemMaster ORDER BY bookcode";
          //  else if (bookcode == "bookName")
                cmd.CommandText = "SELECT ItemName FROM ItemMaster ORDER BY ItemName";

            var rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                src.Add(rdr.GetString(0));
            }
            rdr.Close();
            //---------------------------------------
            data.AddRange(src.ToArray());

            #endregion
        }
        private void dgv_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.F2)
            {
                e.Handled = true;
                dgv.Focus();
                feerecpt_searching d = new feerecpt_searching("ItemMaster");
                d.FormClosed += new FormClosedEventHandler(Search_FormClosed);
                d.ShowDialog(this);
            }




            if (e.KeyCode == Keys.Delete)
                dgv.Rows.RemoveAt(dgv.CurrentRow.Index);

            if (e.KeyCode == Keys.Enter)
            {
                if (dgv.ColumnCount - 8 == dgv.CurrentCell.ColumnIndex)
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
        private void dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            #region calc


            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();

            try
            {

                var rate_ = 0.0;
                var wt_ = "0";
                double amt_ = 0.0;
                double taxableamt_ = 0.0;
                //double ttax_ = 0;
                var cgst = 0.0;
                var sgst = 0.0;
                var igst = 0.0;
                var index = e.RowIndex;

                //'-------------------------------------------------
                cmd.CommandText = "SELECT Unit,rate,hsncode,gstrate FROM ItemMaster WHERE ItemName = '" + dgv.Rows[index].Cells[0].Value + "'";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    if (dr["hsncode"].ToString() != "")
                        dgv.Rows[index].Cells[2].Value = dr["hsncode"].ToString();
                    if (dr["unit"].ToString() != "")
                        dgv.Rows[index].Cells[3].Value = dr["unit"].ToString();

                    if (dr["rate"].ToString() != "")
                        dgv.Rows[index].Cells[5].Value = dr["rate"].ToString();
                    
                    if (GlobalCls._multitax == "y")
                    {
                        double v = Convert.ToDouble(dr["gstrate"].ToString());
                        cgst = Convert.ToDouble(v / 2);
                        sgst = Convert.ToDouble(v / 2);
                        igst = Convert.ToDouble(v);

                       
                        GlobalCls.rate1 = cgst.ToString();
                        GlobalCls.rate2 = cgst.ToString();
                        GlobalCls.rate3 = igst.ToString();

                        addTax();

                    }

                }
                dr.Close();

                //'-------------------------------------------------

                if (dgv.Rows[index].Cells[4].Value != null)
                    wt_ = dgv.Rows[index].Cells[4].Value.ToString();

                if (dgv.Rows[index].Cells[5].Value != null)
                    rate_ = Convert.ToDouble(dgv.Rows[index].Cells[5].Value.ToString());

                amt_ = Convert.ToDouble(wt_) * Convert.ToDouble(rate_);
                dgv.Rows[index].Cells[6].Value = amt_;
                dgv.Rows[index].Cells[7].Value = amt_; //- Convert.ToDouble(dgv.Rows[index].Cells[6].Value);
                taxableamt_ = Convert.ToDouble(dgv.Rows[index].Cells[7].Value);

                if (TAX3.Checked == false)
                {
                    if (GlobalCls._multitax != "y")
                    {
                        dgv.Rows[index].Cells[8].Value = GlobalCls.CGST;
                        dgv.Rows[index].Cells[10].Value = GlobalCls.SGST;
                    }
                    else
                    {
                        dgv.Rows[index].Cells[8].Value = cgst;
                        dgv.Rows[index].Cells[10].Value = sgst;
                    }



                    //dgv.Rows[index].Cells[9].Value = Math.Round(taxableamt_ * Convert.ToDouble(GlobalCls.CGST) / 100, 2);
                    //dgv.Rows[index].Cells[11].Value = Math.Round(taxableamt_ * Convert.ToDouble(GlobalCls.SGST) / 100, 2);
                    //dgv.Rows[index].Cells[12].Value = 0;
                    //dgv.Rows[index].Cells[13].Value = 0;
                    //ttax_ = (Convert.ToDouble(dgv.Rows[index].Cells[9].Value) + Convert.ToDouble(dgv.Rows[index].Cells[11].Value));
                    //dgv.Rows[index].Cells[14].Value = Math.Round((taxableamt_ + ttax_), 2);

                }
                else
                {

                    dgv.Rows[index].Cells[8].Value = 0;
                    dgv.Rows[index].Cells[9].Value = 0;
                    dgv.Rows[index].Cells[10].Value = 0;
                    dgv.Rows[index].Cells[11].Value = 0;

                    //if (GlobalCls._multitax != "y")
                    //dgv.Rows[index].Cells[12].Value = GlobalCls.IGST;
                    //else
                    //dgv.Rows[index].Cells[12].Value = igst;

                    //dgv.Rows[index].Cells[13].Value = Math.Round(taxableamt_ * Convert.ToDouble(GlobalCls.IGST) / 100, 2);
                    //ttax_ = Convert.ToDouble(dgv.Rows[index].Cells[13].Value);
                    //dgv.Rows[index].Cells[14].Value = Math.Round(taxableamt_ + ttax_, 2);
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

                double qty = 0;
                double CGST = 0.0;
                double SGST = 0.0;
                double IGST = 0.0;
                double amtbtax = 0;
                //double amtAftax = 0;



                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.Cells[7].Value != null)
                    {
                        if (Convert.ToDouble(row.Cells[7].Value.ToString()) > 0)
                        {
                            qty = qty + Convert.ToDouble(row.Cells[4].Value.ToString());
                            amtbtax = amtbtax + Convert.ToDouble(row.Cells[7].Value.ToString());
                        }
                    }
                }

                //------------------------

                txttotal.Text = Math.Round(amtbtax, 2).ToString();
                double cartage_ = 0;
                if (txtcartage.Text != "")
                {
                    cartage_ = Math.Round(Convert.ToDouble(txtcartage.Text), 2);
                    amtbtax = amtbtax - cartage_;
                }
                else
                {
                    txtcartage.Text = "0";
                }
                txtcartage.Text = cartage_.ToString();

                //GST Rate Calculation=============================================================

              
                CGST = (amtbtax * Convert.ToDouble(txtRate1.Text) / 100);
                SGST = (amtbtax * Convert.ToDouble(txtRate2.Text) / 100);
                IGST = (amtbtax * Convert.ToDouble(txtRate3.Text) / 100);

                //=================================================================================



                txtQty.Text = Math.Round(qty, 3).ToString();

                txtAmt_CGST.Text = Math.Round(CGST, 2).ToString();
                txtAmt_SGST.Text = Math.Round(SGST, 2).ToString();
                txtAmt_IGST.Text = Math.Round(IGST, 2).ToString();

                txtTAmt_BeforTax.Text = Math.Round(amtbtax, 0).ToString();


                txtTaxAmt_GST.Text = (Convert.ToDouble(txtAmt_CGST.Text) + Convert.ToDouble(txtAmt_SGST.Text) + Convert.ToDouble(txtAmt_IGST.Text)).ToString();


                double amtNet = 0.0;
                double decValue = 0.0;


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
        public void clearf()
        {
            txtState.Text = "UTTAR PRADESH";
            txtStateCode.Text = "09";
            txtCity.Text = "";
            txttotal.Text = "";
            txtTransMode.Text = "";
            txtVehicle.Text = "";
            txtDateSupply.Text = "";
            txtPlaceofSupply.Text = "";

            txtName_billto.Text = "";
            txtAddress_billto.Text = "";
            txtAddress2_billto.Text = "";
            txtAddress3_billto.Text = "";
            txtGST_billto.Text = "";
            txtState_billto.Text = "";
            txtStateCode_billto.Text = "";

            txtName_Shippto.Text = "";
            txtAddress_Shippto.Text = "";
            txtAddress2_Shippto.Text = "";
            txtAddress3_Shippto.Text = "";
            txtAddress4_Shippto.Text = "";

            txtGST_Shippto.Text = "";
            txtState_shippto.Text = "";
            txtStateCode_shippto.Text = "";
            txtOrderNo.Text = "";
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
            txtAddress4_billto.Text = "";
            txtpan.Text = "";

            txtPaN_Shippto.Text = "";
            txtgrNo.Text = "";

            txtPODate.Text = "__/__/____";
            txtGRDate.Text = "__/__/____";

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
            dgv.Rows.Clear();
            txtInvNo.Focus();
        }
        public int maxValues()
        {
            int x1 = 1;
            var con = InitializeDb.StartConnection();
            cmd = new OleDbCommand("select max(InvoiceNo) from sale", con);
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

                if (txtName_Shippto.Text.ToString() == "")
                {
                    MessageBox.Show("Enter Consignee Name.....");
                    txtName_Shippto.Focus();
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

                if (txtQty.Text == "")
                    txtQty.Text = "0";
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

                cmd.CommandText = "SELECT COUNT(*) FROM sale WHERE InvoiceNo = " + txtInvNo.Text + "";
                if ((int)cmd.ExecuteScalar() >= 0)
                {


                    cmd.CommandText = "delete from sale WHERE InvoiceNo = " + txtInvNo.Text + "";
                    cmd.ExecuteScalar();
                    cmd.CommandText = "delete from saleDet WHERE InvoiceNo = " + txtInvNo.Text + "";
                    cmd.ExecuteScalar();

                }


                cmd.CommandText = "INSERT INTO sale(InvoiceNo,INV_Det,InvoiceDate,State_,State_Code," +
                    "City,TransportMode,VehicleNumber,DateOffSupply,PlaceOfSupply,Name_BillTo," +
                    "Address_BillTo,GST_BillTo,State_BillTo,StateCode_BillTo,Name_ShippTo," +
                    "Address_ShippTo,GST_ShippTo,State_ShippTo,StateCode_ShippTo,Tot_Qty," +
                    "Tot_AmtBTax,Tot_CGSTAmt,Tot_SGSTAmt," +
                    "Tot_IGSTAmt,Tot_TaxAmtGST,Tot_AmtAfterTax,Party_Acc,Party_IFSC,inv,igst,AmtWord,TotalValue," +
                    "RoundOff,pan,cgst_per,sgst_per,igst_per,cartage,remarks,pono,grno,Address2_BillTo,Address3_BillTo," +
                    "Address2_ShippTo,Address3_ShippTo,Address4_BillTo,Address4_ShippTo,PAN_ShippTo" +
                    ",TAX1_Value,TAX1_Name,TAX2_Value,TAX2_Name,TAX3_Value,TAX3_Name,PODate,GRDate,Tot_Amount) VALUES('" +
                    txtInvNo.Text + "', '" + lblBillDt.Text + "','" + billdate +
                    "','" + txtState.Text + "', '" + txtStateCode.Text + "','" + txtCity.Text.ToUpper() +
                    "','" + txtTransMode.Text + "', '" + txtVehicle.Text + "','" + txtDateSupply.Text +
                    "','" + txtPlaceofSupply.Text + "', '" + txtName_billto.Text + "','" + txtAddress_billto.Text +
                    "','" + txtGST_billto.Text + "', '" + txtState_billto.Text + "','" + txtStateCode_billto.Text +
                    "','" + txtName_Shippto.Text + "', '" + txtAddress_Shippto.Text + "','" + txtGST_Shippto.Text +
                    "','" + txtState_shippto.Text + "', '" + txtStateCode_shippto.Text +
                    "'," + txtQty.Text + ", " + txtTAmt_BeforTax.Text + "," + txtAmt_CGST.Text +
                    "," + txtAmt_SGST.Text + ", " + txtAmt_IGST.Text + "," + txtTaxAmt_GST.Text + "," + txtTAmt_AfterTax.Text +
                    ",'1','2','" + txtInvNo.Text + "','" + IGST + "','" + txtwords.Text + "'," + txtTotalValue.Text +
                    "," + txtroundoff.Text + ",'" + txtpan.Text + "'," + txtRate1.Text + "," + txtRate2.Text + "," + txtRate3.Text +
                    "," + txtcartage.Text + ",'" + txtrem.Text + "','" + txtOrderNo.Text + "','" + txtgrNo.Text +
                    "','" + txtAddress2_billto.Text + "','" + txtAddress3_billto.Text + "','" + txtAddress2_Shippto.Text +
                    "','" + txtAddress3_Shippto.Text + "','" + txtAddress4_billto.Text +
                    "','" + txtAddress4_Shippto.Text + "','" + txtPaN_Shippto.Text + "','" + check1_value +
                    "','" + txtTAXName1.Text + "','" + check2_value + "','" + txtTAXName2.Text + "','" + check3_value + "','" + txtTAXName3.Text + "','" + txtPODate.Text + "','" + txtGRDate.Text + "'," + txttotal.Text + ")";
                cmd.ExecuteNonQuery();


                //================================================================
                var hsn = "";
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.Cells[6].Value != null)
                    {
                        if (row.Cells[1].Value == null)
                            row.Cells[1].Value = "-";

                        if (row.Cells[2].Value == null)
                            row.Cells[2].Value = "-";

                        if (row.Cells[6].Value == null)
                            row.Cells[6].Value = "0";

                        hsn = row.Cells[2].Value.ToString();

                        cmd.CommandText = "INSERT INTO saleDet (InvoiceNo, ProductName, HSN, UOM, Qty, Rate, TaxableValue) " +
                          "VALUES (@InvoiceNo, @ProductName, @HSN, @UOM, @Qty, @Rate, @TaxableValue)";

                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@InvoiceNo", txtInvNo.Text);
                        cmd.Parameters.AddWithValue("@ProductName", row.Cells[0].Value.ToString());
                        cmd.Parameters.AddWithValue("@HSN", row.Cells[2].Value.ToString());
                        cmd.Parameters.AddWithValue("@UOM", row.Cells[3].Value.ToString());
                        cmd.Parameters.AddWithValue("@Qty", Convert.ToInt32(row.Cells[4].Value));
                        cmd.Parameters.AddWithValue("@Rate", Convert.ToDecimal(row.Cells[5].Value));

                        cmd.Parameters.AddWithValue("@TaxableValue", Convert.ToDecimal(row.Cells[7].Value));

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
        private void cmdRef_Click(object sender, EventArgs e)
        {
            var i = maxValues();
            txtInvNo.Text = i.ToString();
            txtInvDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

            clearf();
            txtDateSupply.Text = DateTime.Now.ToString("dd/MM/yyyy");
            clearf();

        }
        private void search_data()
        {
               #region searchData
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();

            try
            {

                cmd.CommandText = "select * " +
                            "from sale WHERE InvoiceNo = " + txtInvNo.Text + "";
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
                    txtAddress2_billto.Text = dr["Address2_BillTo"].ToString();
                    txtAddress3_billto.Text = dr["Address3_BillTo"].ToString();
                    txtAddress4_billto.Text = dr["Address4_BillTo"].ToString();
                    txtGST_billto.Text = dr["GST_BillTo"].ToString();
                    txtpan.Text = dr["PAN"].ToString();

                    txtState_billto.Text = dr["State_BillTo"].ToString();
                    txtStateCode_billto.Text = dr["StateCode_BillTo"].ToString();

                    txtName_Shippto.Text = dr["Name_ShippTo"].ToString();
                    txtAddress_Shippto.Text = dr["Address_ShippTo"].ToString();
                    txtAddress2_Shippto.Text = dr["Address2_ShippTo"].ToString();
                    txtAddress3_Shippto.Text = dr["Address3_ShippTo"].ToString();
                    txtAddress4_Shippto.Text = dr["Address4_ShippTo"].ToString();
                    txtGST_Shippto.Text = dr["GST_ShippTo"].ToString();
                    txtPaN_Shippto.Text = dr["PAN_ShippTo"].ToString();
                    txtState_shippto.Text = dr["State_ShippTo"].ToString();
                    txtStateCode_shippto.Text = dr["StateCode_ShippTo"].ToString();

                    txtQty.Text = dr["Tot_Qty"].ToString();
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
                    txtOrderNo.Text = dr["pono"].ToString();
                    txtgrNo.Text = dr["grno"].ToString();


                    txtTAXName1.Text = dr["TAX1_Name"].ToString();
                    txtTAXName2.Text = dr["TAX2_Name"].ToString();
                    txtTAXName3.Text = dr["TAX3_Name"].ToString();

                    txtRate1.Text = dr["CGST_per"].ToString();
                    txtRate2.Text = dr["SGST_per"].ToString();
                    txtRate3.Text = dr["IGST_per"].ToString();

                    txtPODate.Text = dr["PODate"].ToString();
                    txtGRDate.Text = dr["GRDate"].ToString();



                }
                dr.Close();
                #endregion


                //------------------------------------------------------------------
                string[] row;
                //txttotal.Text = "0";
                double total = 0;

                dgv.Rows.Clear();


                cmd.CommandText = "SELECT ProductName,HSN,UOM,Qty,Rate,Amount,LessDis,TaxableValue,CGST_Rate,CGST_Amt," +
                "SGST_Rate,SGST_Amt,IGST_Rate,IGST_Amt,Total FROM saleDet  where InvoiceNo=" + txtInvNo.Text + "";
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    row = new string[] { dr["ProductName"].ToString(), dr["LessDis"].ToString(), dr["HSN"].ToString(), dr["UOM"].ToString(), dr["Qty"].ToString(), dr["Rate"].ToString(), dr["amount"].ToString(), dr["TaxableValue"].ToString(), dr["CGST_Rate"].ToString(), dr["CGST_Amt"].ToString(), dr["SGST_Rate"].ToString(), dr["SGST_Amt"].ToString(), dr["IGST_Rate"].ToString(), dr["IGST_Amt"].ToString(), dr["Total"].ToString() };
                    total = total + Convert.ToDouble(dr["TaxableValue"].ToString());
                    dgv.Rows.Add(row);
                }
                dr.Close();

                //txttotal.Text = Math.Round((total), 0).ToString() ; 

            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.Message);
            }

        }
        private void search_Order()
        {
            #region searchData
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();

            try
            {

                cmd.CommandText = "select * from " +
                            "Order_ WHERE InvoiceNo = " + cboOrder.Text + "";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    var podate = dr["OrderDate"].ToString();
                    var grDate = dr["grDate"].ToString();

                    txtPlaceofSupply.Text = dr["InvoiceNo"].ToString();
                    txtOrderNo.Text = dr["OrderNo"].ToString();
                    txtgrNo.Text = dr["grNo"].ToString();

                    txtPODate.Text = podate;
                    txtGRDate.Text = grDate;

                    txtTransMode.Text = dr["TInstruction"].ToString();
                    txtName_billto.Text = dr["Name_BillTo"].ToString();
                    txtAddress_billto.Text = dr["Address_BillTo"].ToString();
                    txtAddress2_billto.Text = dr["Address2_BillTo"].ToString();
                    txtAddress3_billto.Text = dr["Address3_BillTo"].ToString();
                    txtAddress4_billto.Text = dr["Address4_BillTo"].ToString();
                    txtGST_billto.Text = dr["GST_BillTo"].ToString();
                    txtpan.Text = dr["PAN_BillTo"].ToString();

                    txtState_billto.Text = dr["State_BillTo"].ToString();
                    txtStateCode_billto.Text = dr["StateCode_BillTo"].ToString();

                    txtName_Shippto.Text = dr["Name_ShippTo"].ToString();
                    txtAddress_Shippto.Text = dr["Address_ShippTo"].ToString();
                    txtAddress2_Shippto.Text = dr["Address2_ShippTo"].ToString();
                    txtAddress3_Shippto.Text = dr["Address3_ShippTo"].ToString();
                    txtAddress4_Shippto.Text = dr["Address4_ShippTo"].ToString();
                    txtGST_Shippto.Text = dr["GST_ShippTo"].ToString();
                    txtPaN_Shippto.Text = dr["PAN_ShippTo"].ToString();

                    txtState_shippto.Text = dr["State_ShippTo"].ToString();
                    txtStateCode_shippto.Text = dr["StateCode_ShippTo"].ToString();
                }
                dr.Close();

                cmd.CommandText = "select REMARKS from " +
                            "Customer WHERE Name = '" + txtName_billto.Text + "'";
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtrem.Text = dr["REMARKS"].ToString();
                }
                dr.Close();

                #endregion


                //------------------------------------------------------------------
                string[] row;

                dgv.Rows.Clear();

                var st1 = "SELECT OrderDet.DesGoods, OrderDet.Size_,OrderDet.NoofCoil,OrderDet.QtyEachCoil, OrderDet.TotalQty,ItemMaster.Unit,ItemMaster.HSNCode FROM OrderDet  INNER JOIN ItemMaster ON OrderDet.DesGoods = ItemMaster.ItemName where InvoiceNo=" + cboOrder.Text + " order by OrderDet.id";
                //cmd.CommandText = "SELECT DesGoods,Size_,TotalQty FROM orderDet  where InvoiceNo='" + cboOrder.Text + "'";
                cmd.CommandText = st1;
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    row = new string[] { dr["DesGoods"].ToString(), "", dr["HSNCode"].ToString(), dr["unit"].ToString(), dr["NoofCoil"].ToString(), dr["QtyEachCoil"].ToString(), "", dr["TotalQty"].ToString() };
                    dgv.Rows.Add(row);
                }
                dr.Close();
                total();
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
        private void cmdPrint_Click(object sender, EventArgs e)
        {
            //var wrd = InitializeDb.toword(1000);
            CR_show cr = new CR_show();
            cr.case_condtion = "sinv";
            cr.where_condtion = txtInvNo.Text.ToString();
            cr.invType = cboinvtype.Text.ToString();

            if (this.checkPV1.Checked == false)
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
        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                cmd.CommandText = "delete from sale where InvoiceNo=" + txtInvNo.Text + "";
                cmd.ExecuteNonQuery();

                cmd.CommandText = "delete from saleDet where InvoiceNo=" + txtInvNo.Text + "";
                cmd.ExecuteNonQuery();

                clearf();
            }
        }
        private void frmSale_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
                filllist();

        }
        private void button1_Click(object sender, EventArgs e)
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
            txtDateSupply.Text = txtInvDate.Value.ToString();
            DateTime dt = Convert.ToDateTime(txtInvDate.Text);
            DateTime dt1 = Convert.ToDateTime("10/04/2027");
            var a = Math.Round((dt - dt1).TotalDays, 0);
            if (a >= 1)
            {
                MessageBox.Show("License expire . Please renewal....");
                txtInvDate.Focus();
            }
        }
        private void txtcartage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                total();
        }
        private void check_IGST_CheckedChanged(object sender, EventArgs e)
        {
            addTax();
            //total(); 
        }
        private void frmSale_Load(object sender, EventArgs e)
        {
            //this.Width = 1310;
            //this.Height = 750;
        }
        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dgv_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    if (e.ColumnIndex == 1 )
            //        dgv[0, e.RowIndex].ReadOnly = false;
            //    else
            //        dgv[0, e.RowIndex].ReadOnly = true;
            //}
        }
        private void dgv_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            //if (dgv.CurrentCell.ColumnIndex == 0)
            //{
            //    ComboBox combo = e.Control as ComboBox;

            //    if (combo == null)
            //        return;
            //    combo.DropDownStyle = ComboBoxStyle.DropDown;
            //}

            try
            {
                string header = "";
                if (dgv.CurrentCell.ColumnIndex == 0)
                    header = dgv.Columns[0].HeaderText;
         


                if (header.Equals("ProductName"))
                {
                    TextBox auto = e.Control as TextBox;
                    if (auto != null)
                    {
                        auto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        auto.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        AutoCompleteStringCollection data = new AutoCompleteStringCollection();
                        fillitem(data, "bookcode");
                        auto.AutoCompleteCustomSource = data;
                    }
                }
  
                else
                {
                    TextBox auto = e.Control as TextBox;
                    auto.AutoCompleteCustomSource = null;
                }
            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.Message);
            }


        }
        private void cboOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            search_Order();
        }
        private void TAX1_CheckedChanged(object sender, EventArgs e)
        {
            addTax();
            //total(); 
        }
        private void TAX2_CheckedChanged(object sender, EventArgs e)
        {
            addTax();
            //total(); 
        }

        private void txtName_billto_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTransMode_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtVehicle_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtOrderNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtOrderNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.txtPODate.Focus();
            }
        }

        private void txtPODate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.txtgrNo.Focus();
            }
        }

        private void txtgrNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.txtGRDate.Focus();
            }
        }

        private void txtGRDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.txtTransMode.Focus();
            }
        }

        private void txtTransMode_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.txtVehicle.Focus();
            }
        }

        private void cmdSearch_Click(object sender, EventArgs e)
        {
           
                this.txtInvNo.Focus();
                feerecpt_searching d = new feerecpt_searching("sale");
                d.FormClosed += new FormClosedEventHandler(o_FormClosed);
                d.ShowDialog(this);
            
        }
    }
}