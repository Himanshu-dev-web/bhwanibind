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
    public partial class frmProduct : Form
    {
        OleDbCommand cmd;
        public frmProduct()
        {
            InitializeComponent();
            SetSuggest(cmd);
            bind();
        }
        private void SetSuggest(OleDbCommand cmd)
        {
            //var con = InitializeDb.StartConnection();
            //cmd = con.CreateCommand();
            //# region ItemGp
            //cmd.CommandText = "SELECT Name FROM ItemGp ORDER BY Name";
            //var rdr = cmd.ExecuteReader();
            //List<string> src = new List<string>();
            //while (rdr.Read())
            //{
            //    src.Add(rdr.GetString(0));
            //}
            //rdr.Close();
            //var autocomp = new AutoCompleteStringCollection();
            //autocomp.AddRange(src.ToArray());
            //txtPName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //txtPName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //txtPName.AutoCompleteCustomSource = autocomp;
            //# endregion
        }
        private void txtPName_Leave(object sender, EventArgs e)
        {
            //#region fatchCity
            //if (txtPName.Text.ToString() != "")
            //{
            //    var con = InitializeDb.StartConnection();
            //    cmd = con.CreateCommand();
            //    cmd.CommandText = "SELECT * FROM ItemGp WHERE Name = '" + txtPName.Text.ToString() + "'";
            //    OleDbDataReader dr = cmd.ExecuteReader();
            //    if (dr.Read())
            //    {
            //        dr.Close();
            //    }
            //}
            //#endregion
        }
        private void frmProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
            else if (e.KeyCode == Keys.Escape)
            { this.Close(); }
        }
        public void clearFeilds()
        {
            //this.txtPName.Text = "";
             this.txtPName.Focus();
             this.lblId.Text = ""; 
        }
        private void cmdSave_Click_1(object sender, EventArgs e)
        {
            # region ProductAdd
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();
            if (txtPName.Text.ToString() == "")
            {
                MessageBox.Show("Enter Product Name .....");
                txtPName.Focus();
                return;
            }

            if (lblId.Text == "")
                cmd.CommandText = "SELECT COUNT(*) FROM ItemGp WHERE (Name = '" + txtPName.Text.ToString() + "')";
            else
                cmd.CommandText = "SELECT COUNT(*) FROM ItemGp WHERE (Aouto = " + lblId.Text + ")";

            if ((int)cmd.ExecuteScalar() == 0)
            {
                cmd.CommandText = "INSERT INTO ItemGp(name) VALUES('" + txtPName.Text.ToString() + "')";
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Saved ....");
                bind();
                clearFeilds();
            }
            else
            {
                if (MessageBox.Show("This Product Already Exist, Want to Edit ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    cmd.CommandText = "UPDATE ItemGp SET name='" + txtPName.Text +
                    "'  WHERE (Aouto = " + lblId.Text  + ")";
                    if (cmd.ExecuteNonQuery() != 1) MessageBox.Show("Error!");
                    bind();
                    clearFeilds();
                }
            }
            # endregion
            
        }
        private void cmdExit_Click_1(object sender, EventArgs e)
        {
            this.Close(); 
        }
        private void bind()
        {
            #region bind function
            var con = InitializeDb.StartConnection();
            //if (txtPName.Text != " ")
            //{
            //    cmd = new OleDbCommand("Select Name,Aouto as Id from itemgp where Name='" + this.txtPName.Text + "'", con);
            //}

            cmd = new OleDbCommand("Select Name,Aouto as Id from itemgp", con);
            OleDbDataAdapter adp = new OleDbDataAdapter();
            adp.SelectCommand = cmd;
            DataSet ds = new DataSet();

            adp.Fill(ds);
            dgv.DataSource = ds.Tables[0];
            #endregion
        }
        private void cmdDelete_Click_1(object sender, EventArgs e)
        {
            if (txtPName.Text.ToString() == "") 
            {
                MessageBox.Show("Enter Product name ....");
                txtPName.Focus(); 
                return; 
            }
         
           if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var con = InitializeDb.StartConnection();
                cmd = con.CreateCommand();
                
                if (lblId.Text.Length > 0)
                {
                    cmd.CommandText = "delete from ItemGp WHERE (Aouto = " + lblId.Text + ")";
                    cmd.ExecuteNonQuery();
                    clearFeilds();
                    bind(); 
                }

            }
        }
        private void txtPName_TextChanged(object sender, EventArgs e)
        {
            //bind();
        }
       
        private void dgv_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
             lblId.Text= dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
             txtPName.Text = dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
        }
        private void dgv_Leave(object sender, EventArgs e)
        {
                 dgv.EndEdit();
        }

        private void cmdRef_Click(object sender, EventArgs e)
        {
            clearFeilds();
            bind(); 

        }

        private void frmProduct_Load(object sender, EventArgs e)
        {

        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        }
}

