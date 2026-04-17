using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Soft
{
    public partial class frmPurchaseDomestic : Form
    {
        ClassLib cl;
        OleDbCommand cmd;
        OleDbDataReader dr;
        public frmPurchaseDomestic()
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

            cmd.CommandText = "SELECT name FROM firm where Category='fr' order by name";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                this.cboFr.Items.Add(dr.GetString(0));
            }
            dr.Close();

            cmd.CommandText = "SELECT name FROM firm where Category='ex' order by name";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                this.cboExcise.Items.Add(dr.GetString(0));
            }
            dr.Close();




            AddList();

            var i = maxValues();
            txtSNo.Text = i.ToString();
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

                cmd.CommandText = "SELECT * FROM Purchase_Domestic WHERE PurNo = " + Int16.Parse(d) + "";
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
                    cboExcise.Text = dr["ExciseDuty"].ToString();

                    cboFr.Text = dr["Freight"].ToString();  
                    cboPacking.Text = dr["Packing1"].ToString();
                    txtPacking1.Text = dr["Packing2"].ToString();
           
                    txtPayment.Text = dr["PaymentTerm"].ToString();
                    txtRemarks.Text = dr["Remarks"].ToString();
                    cbofirm.Text = dr["FirmName"].ToString();
                 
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
            cmd.CommandText = "select max(PurNo) from Purchase_Domestic";
            var dr = cmd.ExecuteReader();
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

        private void AddList()
        {
            double value;

            #region ListSearch

            DateTime dt;

            if (txtsearch.TextLength > 0)
            {
                cmd.CommandText = "SELECT PurNo,PurDate FROM Purchase_Domestic where PurNo like  '" + txtsearch.Text + "%' order by PurNo";
                
            }
            else
            {
                cmd.CommandText = "SELECT PurNo,PurDate FROM Purchase_Domestic  order by PurNo";
            }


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
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchData();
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
        private void frmPurchaseDomestic_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }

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
        private void cmdaddfirm_Click(object sender, EventArgs e)
        {
            InitializeDb._category = "firm";
            frmFirm fm = new frmFirm();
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

                cmd.CommandText = "SELECT COUNT(*) FROM Purchase_Domestic WHERE PurNo = " + txtSNo.Text.ToString() + "";
                if ((int)cmd.ExecuteScalar() == 0)
                {
                    cmd.CommandText = "INSERT INTO Purchase_Domestic" +
                    "(PurNo, PurDate, CustomerName,QuatationRef, ProductName, ProductSize, Quantity, unit, Weight, Price1, Price2," +
                    "Price3, ExciseDuty,Packing1, Packing2,Freight, PaymentTerm, Remarks, FirmName)" +
                    " VALUES(" + txtSNo.Text + ",'" + StDates.Value + "','" + txtCName.Text + "','" + txtQuatRef.Text + "'," +
                    "'" + cboProduct.Text + "','" + txtPSzie.Text + "','" + txtQty.Text + "'," +
                    "'" + cbounit.Text + "','" + txtweight.Text + "','" + cboPrice.Text + "'," +
                    "'" + cboPrice1.Text + "','" + cboPrice2.Text + "','" + cboExcise.Text + "','" + cboPacking.Text + "'," +
                    "'" + txtPacking1.Text + "','" + cboFr.Text + "','" + txtPayment.Text + "','" + txtRemarks.Text + "','" + cbofirm.Text + "')";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Saved ....");
                    
                }
                else
                {
                    cmd.CommandText = "update Purchase_Domestic set " +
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
                    "ExciseDuty='" + cboExcise.Text + "'," +
                    "Packing1='" + cboPacking.Text + "'," +
                    "Packing2='" + txtPacking1.Text + "'," +
                    "Freight='" + cboFr.Text + "'," +
                    "PaymentTerm='" + txtPayment.Text + "'," +
                    "Remarks='" + txtRemarks.Text + "'," +
                    "FirmName='" + cbofirm.Text + "'" +
                    " where PurNo =" + txtSNo.Text.ToString() + "";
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

        private void cmdPrint_Click(object sender, EventArgs e)
        {
            CR_show cr = new CR_show();
            cr.case_condtion = "pdom";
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
                    cmd.CommandText = "delete from Purchase_Domestic  WHERE PurNo = " + txtSNo.Text + "";
                    cmd.ExecuteNonQuery();
                    cmdRef_Click(sender, e);

                }
                catch (Exception ex)
                { MessageBox.Show(ex.Message); }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GlobalCls.isfirm = false;
            InitializeDb._category = "packing";
            frmFirm fm = new frmFirm();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            GlobalCls.isfirm = false;
            InitializeDb._category = "fr";
            frmFirm fm = new frmFirm();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GlobalCls.isfirm = false;
            InitializeDb._category = "ex";
            frmFirm fm = new frmFirm();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }

        private void frmPurchaseDomestic_Load(object sender, EventArgs e)
        {

        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            AddList(); 
        }
    }
}
