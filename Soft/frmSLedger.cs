using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Soft
{
    public partial class frmSLedger : Form
    {
        //OleDbCommand cmd;

        main obj = null;
        string debtor_creditor = "";
        string code1 = "";

        double dr_ = 0.0;
        Int32 space_ = 0;
        double cr_ = 0.0;
        double closing_ = 0.0;

        public frmSLedger()
        {
            InitializeComponent();

            
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

        private void frmSLedger_Load(object sender, EventArgs e)
        {
            this.Top = 10;
            this.Left = 10;

            this.Height = 700;
            this.Width = 1200;


           main obj = new main();
           var v1 = obj.MaxNo("Sp_Ledger", "RecNo").ToString();
            
            txtRecNo.Text = v1;
            txtAsDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

            SetParty();
            //debtor_creditor = "dr";

            if (GlobalCls.customer_supp == "c")
                this.Text = "Customer Ledger";
            else
                this.Text = "Supplier Ledger";
        }
        public void clearf()
        {

            GlobalCls.value1_ = "n";
            search_data();

            debtor_creditor = "dr";
            cmdSave.Enabled = true;
            dgv.ReadOnly = false;
           

            txtamount.Text = "";
            lbldrcr.Text = "";
            this.Text = "Ledger...";
            obj = new main();
            txtRecNo.Text = obj.MaxNo("Sp_Ledger", "RecNo").ToString();

            cmdDelete.Enabled = true;

            txtParty.Focus();
        }
        public void SetParty()
        {
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();
            if (GlobalCls.customer_supp == "c")
                cmd.CommandText = "SELECT name FROM Customer where Customer_Supplier='c' ORDER BY name";
            else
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

            txtParty.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtParty.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtParty.AutoCompleteCustomSource = autocomp;

           
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
          
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();
            var code = "";
            var str_ = "";

            #region
            if (txtParty.Text.ToString() == "")
            {
                MessageBox.Show("Enter Party...");
                txtParty.Focus();
                return;
            }

            if (txtamount.Text.Length == 0)
            {
                MessageBox.Show("Enter Amount...");
                txtamount.Focus();
                return;
            }
            #endregion

            DateTime Dates = Convert.ToDateTime(txtDate.Text.ToString());

            string text = txtParty.Text;
            var dr = 0.0;
            var cr = 0.0;

            if (radioDR.Checked == true)
                dr = txtamount.Text == "" ? 0 : Convert.ToDouble(txtamount.Text);
            else
                cr = txtamount.Text == "" ? 0 : Convert.ToDouble(txtamount.Text);



            if (txtParty.Text.Length > 0)
            {
                //string[] arr1 = txtParty.Text.ToString().Split(':');
                // if (txtParty.Text.IndexOf(":") > 0)
                code = txtParty.Text;   // arr1[1];

            }

            cmd.CommandText = "SELECT COUNT(*) FROM Sp_Ledger WHERE (RecNo = " + txtRecNo.Text + ")";
            if ((int)cmd.ExecuteScalar() > 0)
            {
                #region update
                cmd.CommandText = "update Sp_Ledger set " +
                "Dates = '" + Dates.ToString("dd/MM/yyyy") +
                "',Code = '" + code +
                "',Particullar = '" + txtdesc.Text +
                "',dr = '" + dr +
                "',cr = '" + cr +
                "',Customer_Supp='" + GlobalCls.customer_supp  + "' where (recno = " + txtRecNo.Text + ")";
                cmd.ExecuteNonQuery();
                #endregion casha
                str_ = "Data Updated...";
                
            }
            else
            {
                #region insert
                cmd.CommandText = "INSERT INTO Sp_Ledger(recno,dates,Code,Particullar,dr," +
                "cr,Customer_Supp) VALUES('" +
                txtRecNo.Text + "', '" + Dates.ToString("dd/MM/yyyy") +
                "','" + code +
                "','" + txtdesc.Text +
                "','" + dr + "','" + cr +
                "','" + GlobalCls.customer_supp + "')";
                cmd.ExecuteNonQuery();
                #endregion casha
                str_ = "Data Saved...";
            }

            search_data();
            Thread.Sleep(20);
            search_data();
            
            clearf();


            

            this.Text = "Ledger...           " + str_;
            
        }
        private void txtRecNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GlobalCls.value1_ = "n";
                searchNo();
                search_data();
                txtDate.Focus();
            }
        }

        private void txtDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtParty.Focus();
            }
        }

        private void txtParty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
               
               
                txtParty.Text = txtParty.Text.ToUpper();
                

                txtdesc.BackColor = Color.LemonChiffon;
                GlobalCls.value1_ = "n";
                search_data();

                txtdesc.Focus();
                txtdesc.SelectionStart = space_;
                txtdesc.DeselectAll();

            }
        }
        private void txtdesc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtamount.Focus();
            }
        }
        private void search_data()
        {
            try

            {

                var code_ = "";
                dr_ = 0;
                cr_ = 0;
                closing_ = 0;
                txtop.Text = "0";

                dgv.Rows.Clear();

   
                if (txtParty.Text.Length > 0)
                {
                        code_ = txtParty.Text;
                        code1 = txtParty.Text;
                        cmdPrint.Enabled = true;
                   
                }

                #region fill grid

                main obj = new main();
                DateTime dt;



                debtor_creditor = "dr";



                var DateAsOn = Convert.ToDateTime(txtAsDate.Text).ToString("MM/dd/yyyy");
                var bal_new = 0.0;

          

               #region debtors         


                DataTable dtbl = new DataTable();
                    
                var _st = "";
                Thread.Sleep(100);
                if (GlobalCls.customer_supp == "c")
                {
                    _st = "SELECT '' as billtype,RecNo,FORMAT(Dates, 'dd/MM/yyyy') AS Dates,Particullar,code,Dr,Cr,type " +
                    "FROM   SpReceiveIssuePartyQry WHERE(code= '" + code1 + "') order BY Dates,RecNo";
                }
                else
                {
                    _st = "SELECT '' as billtype,RecNo,FORMAT(Dates, 'dd/MM/yyyy') AS Dates,Particullar,code,Dr,Cr,type " +
                     "FROM   SpReceiveIssueSuppQry WHERE(code= '" + code1 + "') order BY Dates,RecNo";

                }

                Thread.Sleep(10);
                var con = InitializeDb.StartConnection();
                using (OleDbCommand cmd_ = new OleDbCommand(_st, con))
                {
                    cmd_.CommandType = CommandType.Text;

                    using (OleDbDataReader reader = cmd_.ExecuteReader())
                    {
                        Thread.Sleep(10);
                        dtbl.Load(reader); // Load fresh data
                    }
                }

                Thread.Sleep(10);
                dgv.DataSource = null;
                string[] row;
                dgv.Rows.Clear();


                var bal_ = "";
                lblcrdr_op.Text = "";
                var drcr = "";
                var v1 = 0;



                foreach (DataRow dr in dtbl.Rows)
                {
                        dt = Convert.ToDateTime(dr["Dates"].ToString());
                        if (dr["Particullar"].ToString() == "Opening")
                        {
                            v1 = 0;
                            drcr = double.Parse(dr["bal"].ToString()) < 0 ? "Cr" : "Dr";
                            dt = Convert.ToDateTime(GlobalCls.fdate);
                            lblcrdr_op.Text = drcr;
                            if (drcr == "Cr")
                                txtop.Text = dr["cr"].ToString();
                            else
                                txtop.Text = dr["dr"].ToString();
                        }

                        if (dr["Particullar"].ToString() != "Opening")
                        {
                            v1 = 1;
                            if (dr["dr"] != null)
                                dr_ = dr_ + Convert.ToDouble(dr["dr"].ToString());

                            if (dr["cr"] != null)
                                cr_ = cr_ + Convert.ToDouble(dr["cr"].ToString());
                        }

                        lbldrcr.Text = drcr;

                        var particullar = dr["Particullar"].ToString();

                        if (v1 == 0)
                        {
                            bal_new = bal_new + closing_;
                            closing_ = Convert.ToDouble(String.Format("{0:0.00}", dr["bal"]));
                            //particullar = particullar + bal_new;
                        }
                        else
                        {
                            bal_new = bal_new + (Convert.ToDouble(dr["dr"]) - Convert.ToDouble(dr["cr"]));
                            drcr = double.Parse(bal_new.ToString()) < 0 ? "Cr" : "Dr";
                            lbldrcr.Text = drcr;
                            //particullar = particullar + bal_new;
                            closing_ = Convert.ToDouble(String.Format("{0:0.00}", bal_new));
                            bal_ = Math.Abs(bal_new).ToString();

                        }

                        bal_ = Math.Round(Convert.ToDouble(bal_), 2).ToString();

                        row = new string[] { dr["billtype"].ToString(), dr["RecNo"].ToString(), dt.ToString("dd/MM/yyyy"), particullar, String.Format("{0:0.00}", dr["dr"]), String.Format("{0:0.00}", dr["cr"]), String.Format("{0:0.00}", bal_), drcr, dr["type"].ToString() };
                        dgv.Rows.Add(row);


                    }


                    //dr.Close();

                    #endregion
                //}
                //else
                //{
                    // creditors(con, code_, DateAsOn);
                    // return;
                //}

                if (dgv.Rows.Count > 1)
                {
                    dgv.AllowUserToAddRows = false;
                    dgv.Rows[dgv.Rows.Count - 1].DefaultCellStyle.BackColor = Color.Aquamarine;
                }

                txtDr.Text = dr_.ToString();
                txtCr.Text = cr_.ToString();
                txtclosing.Text = closing_.ToString();

                if (txtop.Text.Length > 0)
                {
                    txtop.Text = Math.Round(Convert.ToDouble(txtop.Text), 2).ToString();
                }

                if (closing_ < 0.0)
                {
                    txtclosing1.Text = Math.Abs(closing_).ToString();
                    lblCRDR_closing.Text = "Cr";
                }
                else
                {
                    txtclosing1.Text = closing_.ToString();
                    lblCRDR_closing.Text = "Dr";
                }

                //MessageBox.Show("aaaa");

                #endregion
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void txtamount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtamount.Text.Length > 0)
                {
                    cmdSave.Focus();
                }
            }
        }
        void viewForm(int rowindex)
        {
            try
            {
                cmdDelete.Enabled = true;
                if (dgv.SelectedCells[8].Value.ToString() == "n")
                {
                  

                    var code_ = "";

                 

                    code_ = txtParty.Text;



                    txtRecNo.Text = dgv.SelectedCells[1].Value.ToString();
                    searchNo();
                    

                    cmdDelete.Enabled = true;
                    cmdSave.Enabled = true;
                    GlobalCls.value1_ = "y";
                    
                }
                else
                {
                    cmdDelete.Enabled = false;
                }
            }
            catch
            {
                //MessageBox.Show("" + ex1.Message);
            }
        }
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            viewForm(e.RowIndex);
        }
        void searchNo()
        {
            #region searchData

            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();

            var code_ = "";


            txtParty.Text = "";
            txtdesc.Text = "";
            txtamount.Text = "";



            dgv.Columns["Dr"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["Cr"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["Balance"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["DrCr"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;


            if (GlobalCls.customer_supp == "c")
            {
                cmd.CommandText = "select recNo,Dates,AgentName,code,Particullar,Dr,Cr,'' as gledger" +
                "  from SpReceiveIssuePartyQry WHERE (recNo = " + txtRecNo.Text + ")";
            }
            else
            {
                cmd.CommandText = "select recNo,Dates,AgentName,code,Particullar,Dr,Cr,'' as gledger" +
                  "  from SpReceiveIssueSuppQry WHERE (recNo = " + txtRecNo.Text + ")";

            }

            OleDbDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {

                txtRecNo.Text = dr["recNo"].ToString();
                txtDate.Text = dr["Dates"].ToString();
                txtParty.Text = dr["Code"].ToString();
                code_ = dr["Code"].ToString();


                txtdesc.Text = dr["Particullar"].ToString();
                if (double.Parse(dr["dr"].ToString()) > 0)
                {
                    txtamount.Text = dr["dr"].ToString();
                    radioDR.Checked = true;
                }
                else
                {
                    txtamount.Text = dr["cr"].ToString();
                    radioCr.Checked = true;
                }
            }
            dr.Close();




            #endregion
        }
        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var con = InitializeDb.StartConnection();
                var cmd = con.CreateCommand();

                cmd.CommandText = "delete from Sp_Ledger where (recNo=" + txtRecNo.Text + ")";
                cmd.ExecuteNonQuery();
                search_data();
                search_data();

                clearf();
                this.Text = "Ledger" + "       Data Deleted...";
            }
        }
        private void cmdRef_Click(object sender, EventArgs e)
        {
            
            clearf();
        }

        private void txtRecNo_TextChanged(object sender, EventArgs e)
        {

        }
        private void GetPLedger(string rpt)
        {
            DataTable dt = new DataTable();


            dt.Columns.Add("RecNo");
            dt.Columns.Add("RecDate");
            dt.Columns.Add("Party");
            dt.Columns.Add("AsOn");

            dt.Columns.Add("BillType");
            dt.Columns.Add("Bill");
            dt.Columns.Add("BillDate");
            dt.Columns.Add("Narration");
            dt.Columns.Add("DrAmt");
            dt.Columns.Add("CrAmt");
            dt.Columns.Add("Balance");
            dt.Columns.Add("DrCr");
            dt.Columns.Add("City");

            var col_ = 0;

            switch (rpt)
            {
                case "particullar":
                    #region Fill Data table for particullar party
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.Cells[0].Value != null)
                        {
                            DataRow dRow = dt.NewRow();
                            col_ = 0;
                            dRow[col_] = txtRecNo.Text;
                            col_ = col_ + 1;
                            dRow[col_] = txtDate.Text;
                            col_ = col_ + 1;
                            dRow[col_] = txtParty.Text;
                            col_ = col_ + 1;
                            dRow[col_] = txtAsDate.Text;
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                col_ = col_ + 1;
                                if (cell.Value.ToString().IndexOf("(") != -1)
                                {
                                    var ss_ = cell.Value.ToString().Substring(0, cell.Value.ToString().IndexOf("("));
                                    dRow[col_] = ss_;
                                }
                                else
                                {
                                    dRow[col_] = cell.Value;
                                }
                            }
                            dt.Rows.Add(dRow);
                        }
                    }
                    #endregion
                    break;
                case "alphabat":

                    #region Fill Data table for Aplphabat wise
                    //foreach (DataGridViewRow row in dgv1.Rows)
                    //{
                    //    if (row.Cells[0].Value != null)
                    //    {
                    //        DataRow dRow = dt.NewRow();
                    //        foreach (DataGridViewCell cell in row.Cells)
                    //        {
                    //            dRow[cell.ColumnIndex] = cell.Value;
                    //        }
                    //        dt.Rows.Add(dRow);
                    //    }
                    //}
                    #endregion
                    break;
                case "citywise":

                    #region Fill Data table for City wise
                    //foreach (DataGridViewRow row in dgv1.Rows)
                    //{
                    //    if (row.Cells[0].Value != null)
                    //    {
                    //        DataRow dRow = dt.NewRow();
                    //        foreach (DataGridViewCell cell in row.Cells)
                    //        {
                    //            dRow[cell.ColumnIndex] = cell.Value;
                    //        }
                    //        dt.Rows.Add(dRow);
                    //    }
                    //}
                    #endregion
                    break;
            }


            DataTable dt_copy = new DataTable();
            dt.TableName = "CopyTable";
            GlobalCls.DTLedger = dt.Copy();


        }
        private void cmdPrint_Click(object sender, EventArgs e)
        {
            GetPLedger("particullar");
            CR_show cr = new CR_show();
            cr.case_condtion = "pledger";
            cr.rptName = "Sponsledger.rpt";
            cr.where_condtion = code1;
            Cursor.Current = Cursors.WaitCursor;
            cr.Show();
            Cursor.Current = Cursors.Default;
        }

        private void txtParty_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
