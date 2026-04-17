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
    public partial class frmSaleRpt : Form
    {
        OleDbCommand cmd;

        public frmSaleRpt()
        {
            InitializeComponent();
            addParty();
        }
        void addParty()
        {
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();

            var type_ = "";

            if (cborpt.Text == "Purchase Register")
                type_ = "s";
            else
                type_ = "c";

            cboparty.Items.Clear();
            cmd.CommandText = "SELECT name FROM Customer where Customer_Supplier='" + type_ + "'  ORDER BY name";
            var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                cboparty.Items.Add(rdr.GetString(0));
            }
            rdr.Close();

            cboItem.Items.Clear();
            cmd.CommandText = "SELECT ItemName FROM ItemMaster  group by ItemName";
            var rdr1 = cmd.ExecuteReader();
            while (rdr1.Read())
            {
                cboItem.Items.Add(rdr1.GetString(0));
            }
            rdr.Close();



        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
        void update()
        {
           

        using (var con = InitializeDb.StartConnection())
        {
                  

            // 1. Read HSN from ProductSheet
            Dictionary<string, string> invoiceToHSN = new Dictionary<string, string>();

            string productQuery = "SELECT InvoiceNo, HSN FROM SaleDet";
            using (OleDbCommand cmd = new OleDbCommand(productQuery, con))
            using (OleDbDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string invoiceNo = reader["InvoiceNo"].ToString();
                    string hsn = reader["HSN"].ToString();

                    if (!string.IsNullOrWhiteSpace(hsn) && hsn != "-" && !invoiceToHSN.ContainsKey(invoiceNo))
                    {
                        invoiceToHSN[invoiceNo] = hsn;
                    }
                }
            }

            // 2. Loop through and update InvoiceSheet
            foreach (var kvp in invoiceToHSN)
            {
                string updateQuery = $"UPDATE sale SET HSN = '{kvp.Value}' WHERE InvoiceNo = {kvp.Key}";
                using (OleDbCommand updateCmd = new OleDbCommand(updateQuery, con))
                {
                    updateCmd.ExecuteNonQuery();
                }
            }
             
        }


    }
    private void cmdPrint_Click(object sender, EventArgs e)
        {

            string  vFDate, vTDate;
            vFDate = Convert.ToDateTime(txtDtFrom.Text).ToShortDateString();
            vTDate = Convert.ToDateTime(txtDtTo.Text).ToShortDateString();

            
            
            CR_show cr = new CR_show();
            cr.case_condtion = "salelist";

            if (cborpt.Text == "Purchase Register")
            {
                if (cboparty.Text == "")
                    cr.where_condtion = "Between  Format(#" + vFDate + "#, 'mm/dd/yyyy') And   Format(#" + vTDate + "#, 'mm/dd/yyyy') ";
                else
                    cr.where_condtion = "Between  Format(#" + vFDate + "#, 'mm/dd/yyyy') And   Format(#" + vTDate + "#, 'mm/dd/yyyy') and Name_BillTo='" + cboparty.Text + "'";
            }
            else
            {
                if (cboparty.Text == "")
                    cr.where_condtion = "Between  Format(#" + vFDate + "#, 'mm/dd/yyyy') And  Format(#" + vTDate + "#, 'mm/dd/yyyy') ";
                else
                    cr.where_condtion = "Between  Format(#" + vFDate + "#, 'mm/dd/yyyy') And  Format(#" + vTDate + "#, 'mm/dd/yyyy') and Name_BillTo='" + cboparty.Text + "'";

            }



            cr.invType = "salelist";

            if (cborpt.Text == "Sale Register")
            {
                cr.invType_sub = "taxregister";
                update();
            }
            else if (cborpt.Text == "Sale Invoice Register")
                cr.invType_sub = "saleregister";
            else if (cborpt.Text == "Tax Register with Tax")
                cr.invType_sub = "TaxRegister_wt";
            else if (cborpt.Text == "Challan Register")
                cr.invType_sub = "ChallanRegister";
            else if (cborpt.Text == "Purchase Register")
                cr.invType_sub = "PurchaseRegister";
            else if (cborpt.Text.Trim() == "Challan Register Party & Product Wise")
            {
                cr.invType_sub = "ChallanRegister_New";

                if (cboItem.Text != "")
                    cr.value1 = cboItem.Text;
                else
                {
                    MessageBox.Show("Select The Item Name...");
                    cboItem.Focus();
                    return;
                }

                if (cboparty.Text == "")
                { 
                    MessageBox.Show("Select The Party Name...");
                    cboparty.Focus();
                    return;
                }

            }







            if (cr.invType != "")
            {
                Cursor.Current = Cursors.WaitCursor;
                cr.Show();
                Cursor.Current = Cursors.Default;
            }

        }

        private void frmSaleRpt_Load(object sender, EventArgs e)
        {
            txtDtFrom.Text =GlobalCls.fdate.ToString();  
        }

        private void cborpt_SelectedIndexChanged(object sender, EventArgs e)
        {
            addParty();

            if (cborpt.Text.Trim()== "Challan Register Party & Product Wise")
            {

                label4.Visible = true;
                cboItem.Visible = true;
            }
            else
            {
                label4.Visible = false;
                cboItem.Visible = false;
            }



        }
    }
}
