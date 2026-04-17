using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Soft
{
    public partial class frmItemColor : Form
    {
        OleDbCommand cmd;

        public frmItemColor()
        {
            InitializeComponent();
            try
            {
                fillList();
            }
            catch { }
        }
        public void fillList()
        {
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT distinct itemName FROM ItemMaster ORDER BY itemName";
            cboitem.Items.Clear(); 
            var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                if (rdr["itemname"] != null)
                cboitem.Items.Add(rdr.GetString(0));
            }
            rdr.Close();

            cbosize.Items.Clear() ; 
            cmd.CommandText = "SELECT distinct Isize FROM ItemMaster_Colour ORDER BY Isize";
            rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                if (rdr["isize"] != null)
                cbosize.Items.Add(rdr.GetString(0));
            }
            rdr.Close();

            cboItemcode.Items.Clear(); 
            cmd.CommandText = "SELECT distinct Code FROM ItemMaster_Colour ORDER BY Code";
            rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                if (rdr["code"] != null)
                cboItemcode.Items.Add(rdr.GetString(0));
            }
            rdr.Close();

            cboColor.Items.Clear();
            cmd.CommandText = "SELECT distinct Colour FROM ItemMaster_Colour ORDER BY Colour";
            rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                if (rdr["colour"] != null)
                cboColor.Items.Add(rdr.GetString(0));
            }
            rdr.Close();
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
        public void clearFeilds()
        {
            cboItemcode.Text = "";
            cboitem.Text = "";
            cbosize.Text = "";
            cboColor.Text = ""; 

        }
        private void cmdref_Click(object sender, EventArgs e)
        {
            clearFeilds();
            fillList();
            bind();
        }
        private void bind()
        {
            #region bind function
            try
            {

                var con = InitializeDb.StartConnection();
                if (cboitem.Text != "")
                    cmd = new OleDbCommand("Select ItemName,Code,Colour,ISize,ID from ItemMaster_Colour where itemname='" + cboitem.Text + "' ORDER BY ItemName", con);
                else
                    cmd = new OleDbCommand("Select ItemName,Code,Colour,ISize,Id from ItemMaster_Colour ORDER BY ItemName", con);

                OleDbDataAdapter adp = new OleDbDataAdapter();
                adp.SelectCommand = cmd;
                DataSet ds = new DataSet();

                adp.Fill(ds);
                dgv.DataSource = ds.Tables[0];
                dgv.Columns[0].Width = 300;
                dgv.Columns[1].Width = 100;
                dgv.Columns[2].Width = 80;
                dgv.Columns[3].Width = 80;
                dgv.Columns[4].Width = 30;
            }
            catch { }
            
            #endregion
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();
            # region validate
            if (cboitem.Text.ToString() == "")
            {
                MessageBox.Show("Select Item Name .....");
                cboitem.Focus();
                return;
            }

            if (cboItemcode.Text.ToString() == "")
            {
                MessageBox.Show("Enter Item Code .....");
                cboItemcode.Focus();
                return;
            }

            if (cbosize.Text.ToString() == "")
            {
                MessageBox.Show("Enter Item Size .....");
                cbosize.Focus();
                return;
            }

            if (cboColor.Text.ToString() == "")
            {
                MessageBox.Show("Enter Item Color .....");
                cboColor.Focus();
                return;
            }


            #endregion

           try
           {

                if (lblId.Text == "")
                    cmd.CommandText = "SELECT COUNT(*) FROM ItemMaster_Colour WHERE (ItemName='" + cboitem.Text + "' and colour='" + cboColor.Text + "' and isize='" + cbosize.Text + "')";
                else
                    cmd.CommandText = "SELECT COUNT(*) FROM ItemMaster_Colour where (ItemName='" + cboitem.Text + "' and colour='" + cboColor.Text + "' and isize='" + cbosize.Text + "')";

                if ((int)cmd.ExecuteScalar() == 0)
                {
                    cmd.CommandText = "INSERT INTO ItemMaster_Colour(ItemName,Code,Colour,ISize) VALUES('" + cboitem.Text.ToString() + "','" + cboItemcode.Text.ToString() + "','" + cboColor.Text + "','" + cbosize.Text + "')";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Saved ....");
                    bind();
                    clearFeilds();
                }
                else
                {
                    if (MessageBox.Show("Want to Edit ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        cmd.CommandText = "UPDATE ItemMaster_Colour SET Itemname='" + cboitem.Text +
                        "',Itemcode='" + cboItemcode.Text + "',Colour='" + cboColor.Text + "',ISize='" + cbosize.Text + "' (ItemName='" + cboitem.Text + "' and colour='" + cboColor.Text + "' and isize='" + cbosize.Text + "')";
                        if (cmd.ExecuteNonQuery() != 1) MessageBox.Show("Error!");
                        bind();
                        clearFeilds();
                    }
                }
            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.Message);
            }

        }

        private void cboitem_SelectedIndexChanged(object sender, EventArgs e)
        {
            bind();  
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                cboitem.Text = dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
                cboItemcode.Text = dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
                cboColor.Text = dgv.Rows[e.RowIndex].Cells[2].Value.ToString();
                cbosize.Text = dgv.Rows[e.RowIndex].Cells[3].Value.ToString();
                lblId.Text = dgv.Rows[e.RowIndex].Cells[4].Value.ToString();
            }
            catch (Exception e_) {
                MessageBox.Show(e_.Message); 
            }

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
                    cmd.CommandText = "delete from ItemMaster_Colour WHERE (id = " + lblId.Text + ")";
                    cmd.ExecuteNonQuery();
                    clearFeilds();
                    bind();
                }

            }

        }

    }
}
