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
    public partial class frmItem : Form
    {
        OleDbCommand cmd;

        public frmItem()
        {
            InitializeComponent();

            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT Name FROM ItemGp ORDER BY Name";
            var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                cbogp.Items.Add(rdr.GetString(0));
            }
            rdr.Close();


            cbogp.Text = this.cbogp.Items[0].ToString();
            bind();
          
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }
        private void bind()
        {
            #region bind function
            var con = InitializeDb.StartConnection();

            if (cbogp.Text=="")
                cmd = new OleDbCommand("Select ItemName,ItemGp,Rate,Unit,HSNCode,GSTRate,Aouto as Id from ItemMaster ORDER BY ItemName", con);
            else
                cmd = new OleDbCommand("Select ItemName,ItemGp,Rate,Unit,HSNCode,GSTRate,Aouto as Id from ItemMaster where itemgp='" + cbogp.Text + "' ORDER BY ItemName", con);

            OleDbDataAdapter adp = new OleDbDataAdapter();
            adp.SelectCommand = cmd;
            DataSet ds = new DataSet();

            adp.Fill(ds);
            dgv.DataSource = ds.Tables[0];

            dgv.Columns[0].Width = 300;
            dgv.Columns[1].Width = 100;
            dgv.Columns[2].Width = 80;
            dgv.Columns[3].Width = 80;
            dgv.Columns[4].Width = 80;
            dgv.Columns[5].Width = 80;


            cmd.CommandText = "SELECT Name FROM unitname ORDER BY Name";
            var rdr = cmd.ExecuteReader();
            cbounit.Items.Clear(); 
            while (rdr.Read())
            {
                cbounit.Items.Add(rdr.GetString(0));
            }
            rdr.Close();



            #endregion
        }
         public void clearFeilds()
        {
             //this.cbogp.Text ="";
             this.txtitem.Text="";
             this.txtrate.Text="";
             txtop.Text="";
             this.lblId.Text = "";
             this.txtHSNcode.Text = "";
             this.cbounit.Text = "";
             this.txtgstrate.Text = ""; 
             this.cbogp.Focus(); 
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();
            # region validate
            if (cbogp.Text.ToString() == "")
            {
                MessageBox.Show("Select Group Name .....");
                cbogp.Focus();
                return;
            }

            if (txtitem.Text.ToString() == "")
            {
                MessageBox.Show("Enter Item Name .....");
                txtitem.Focus();
                return;
            }
            if (txtrate.Text=="") 
            txtrate.Text="0";
            if (txtop.Text=="") 
            txtop.Text="0";


           #endregion

            try
            {

                if (lblId.Text == "")
                    cmd.CommandText = "SELECT COUNT(*) FROM itemmaster WHERE (itemName = '" + txtitem.Text.ToString() + "')";
                else
                    cmd.CommandText = "SELECT COUNT(*) FROM itemmaster WHERE (Aouto = " + lblId.Text + ")";

                if ((int)cmd.ExecuteScalar() == 0)
                {
                    cmd.CommandText = "INSERT INTO ItemMaster(ItemGp,ItemName,Rate,OpeningStock,hsncode,unit,GSTRate) VALUES('" + cbogp.Text.ToString() + "','" + txtitem.Text.ToString() + "'," + txtrate.Text + "," + txtop.Text + ",'" + txtHSNcode.Text + "','" + cbounit.Text + "','" + txtgstrate.Text  + "')";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Saved ....");
                    bind();
                }
                else
                {
                    if (MessageBox.Show("Want to Edit ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        cmd.CommandText = "UPDATE Itemmaster SET ItemGp='" + cbogp.Text +
                        "',ItemName='" + txtitem.Text + "',rate=" + txtrate.Text + ",hsncode='" + txtHSNcode.Text + "',unit='" + cbounit.Text + "',gstrate='" + txtgstrate.Text + "'  WHERE (Aouto = " + lblId.Text + ")";
                        if (cmd.ExecuteNonQuery() != 1) MessageBox.Show("Error!");
                        bind();
                        
                    }
                }

                //============Unit Master==================
                cmd.CommandText = "SELECT COUNT(*) FROM unitname WHERE (name = '" + cbounit.Text + "')";
                if ((int)cmd.ExecuteScalar() == 0)
                {
                    cmd.CommandText = "insert into unitname(Name) values('" + cbounit.Text + "')";
                    if (cmd.ExecuteNonQuery() != 1) MessageBox.Show("Error!");
                }
                //==========================================
                clearFeilds();
            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.Message);  
            }
            
        }

        private void cbogp_SelectedIndexChanged(object sender, EventArgs e)
        {
            bind(); 
        }

      
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                lblId.Text = dgv.Rows[e.RowIndex].Cells[4].Value.ToString();
                txtitem.Text = dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
                cbogp.Text = dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtrate.Text = dgv.Rows[e.RowIndex].Cells[2].Value.ToString();
                cbounit.Text = dgv.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtHSNcode.Text = dgv.Rows[e.RowIndex].Cells[4].Value.ToString();
                txtgstrate.Text = dgv.Rows[e.RowIndex].Cells[5].Value.ToString();
                lblId.Text = dgv.Rows[e.RowIndex].Cells[6].Value.ToString();
            }
            catch (Exception e_) {
                MessageBox.Show(e_.Message);
            }


        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (lblId.Text.ToString() == "")
            {
                MessageBox.Show("Select Item name ....");
                return;
            }

            if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var con = InitializeDb.StartConnection();
                cmd = con.CreateCommand();

                if (lblId.Text.Length > 0)
                {
                    cmd.CommandText = "delete from Itemmaster WHERE (Aouto = " + lblId.Text + ")";
                    cmd.ExecuteNonQuery();
                    clearFeilds();
                    bind();
                }

            }
        }

        private void cmdRef_Click(object sender, EventArgs e)
        {
            
            clearFeilds();
            //cbogp.Text = "Gas Equipment"; 
            bind();
            cbogp.Focus();  
        }
    }
}
