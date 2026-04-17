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
 public partial class frmTransPorter : Form
 {
 private OleDbCommand cmd;
 public frmTransPorter()
 {
 InitializeComponent();
 var con = InitializeDb.StartConnection();
 cmd = con.CreateCommand();
 # region city
        cmd.CommandText = "SELECT name FROM Transport ORDER BY name";
        var rdr = cmd.ExecuteReader();
        List<string> src = new List<string>();
        while (rdr.Read())
        {
            src.Add(rdr.GetString(0));
        }
        rdr.Close();
            var autocomp = new AutoCompleteStringCollection();
        autocomp.AddRange(src.ToArray());
        txtFirm.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        txtFirm.AutoCompleteSource = AutoCompleteSource.CustomSource;
        txtFirm.AutoCompleteCustomSource = autocomp;
        #endregion
 }
 private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
 private void cmdExit_Click_1(object sender, EventArgs e)
        {
            this.Close(); 
        }
 private void cmdSave_Click_1(object sender, EventArgs e)
  {
          # region Add_Firm
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();
            if (txtFirm.Text.ToString() == "")
            {
                MessageBox.Show("Enter Customer Name .....");
                txtFirm.Focus();
                return;
            }
            cmd.CommandText = "SELECT COUNT(*) FROM Transport WHERE name = '" + txtFirm.Text.ToString() + "'";
            if ((int)cmd.ExecuteScalar() == 0)
            {
                cmd.CommandText = "INSERT INTO Transport(name) VALUES('" + txtFirm.Text.ToUpper()  + "')";
                cmd.ExecuteNonQuery();
                this.txtFirm.Text = "";
                this.txtFirm.Focus();
                MessageBox.Show("Record Saved ....");
            }
            #endregion
 }
 private void cmdDelete_Click(object sender, EventArgs e)
        {
          #region delete firm
            if (txtFirm.Text.ToString() == "") { return; }
            if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    var con = InitializeDb.StartConnection();
                    cmd = con.CreateCommand();
                    cmd.CommandText = "delete from Transport WHERE name = '" + txtFirm.Text.ToString() + "'";
                    cmd.ExecuteNonQuery();
                    this.txtFirm.Text = "";
                    this.txtFirm.Focus();
                }
                catch (Exception ex)
                { MessageBox.Show(ex.Message); }
            }
            #endregion 
         }
}
}
