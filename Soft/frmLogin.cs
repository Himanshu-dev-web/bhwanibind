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
    public partial class frmLogin : Form
    {
        OleDbCommand cmd;
        public frmLogin()
        {
            InitializeComponent();
            var con = InitializeDb.StartConnection_info();
            cmd = con.CreateCommand();

            cmd.CommandText = "SELECT directory FROM datadir order by directory DESC";
            var dr = cmd.ExecuteReader();
            cboyrs.Items.Clear();
            while (dr.Read())
            {
                cboyrs.Items.Add(dr["directory"].ToString());
            }


            if (cboyrs.Items.Count > 0)
            {
                cboyrs.SelectedIndex = 0;
            }

        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            GlobalCls.session_ = cboyrs.Text;

            if (cboyrs.Text=="")
            {
                MessageBox.Show("Select Years");
                cboyrs.Focus();
                return;
            }

            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();

            cmd.CommandText = "SELECT * FROM loginpassword where usrname='" + txtUName.Text + "' and usrpassword='" + txtPass.Text + "'";
            var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                GlobalCls._username = txtUName.Text;
                GlobalCls._password = txtPass.Text;   

                this.Close();
            }

            #region global Variable
            cmd = new OleDbCommand("select CGST,SGST,IGST,TAX1,TAX2,TAX3,cname,acc,IFCS,UNIT_,Invoivcecondition,court,PAN,bank,cm1,cm2,multitax from setup1", con);
            OleDbDataReader rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                GlobalCls.CGST = rdr["cgst"].ToString();
                GlobalCls.SGST = rdr["sgst"].ToString();
                GlobalCls.IGST = rdr["igst"].ToString();

                GlobalCls.CGSTTax1 = rdr["tax1"].ToString();
                GlobalCls.SGSTTax2 = rdr["tax2"].ToString();
                GlobalCls.IGSTTax2 = rdr["tax3"].ToString();

                GlobalCls.rate1 = rdr["CGST"].ToString();
                GlobalCls.rate2 = rdr["SGST"].ToString();
                GlobalCls.rate3 = rdr["IGST"].ToString();



                GlobalCls.Cname = rdr["cname"].ToString();
                GlobalCls.accNumber = rdr["acc"].ToString();
                GlobalCls.IFCS = rdr["IFCS"].ToString();

                GlobalCls.unit_ = rdr["UNIT_"].ToString();
                GlobalCls.rem1_ = rdr["Invoivcecondition"].ToString();
                GlobalCls.rem2_ = rdr["court"].ToString();

                GlobalCls.PAN = rdr["pan"].ToString();

                GlobalCls._bank = rdr["bank"].ToString();
                GlobalCls._cm1 = rdr["cm1"].ToString();
                GlobalCls._cm2 = rdr["cm2"].ToString();
                GlobalCls._multitax = rdr["multitax"].ToString();

            }
            rdr.Close();
            #endregion
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();  

        }

        private void txtPass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtUName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void cboyrs_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            { txtUName.Focus(); }
        }
    }
}
