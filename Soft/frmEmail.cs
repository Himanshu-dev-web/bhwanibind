using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;
namespace Soft
{
    public partial class frmEmail : Form
    {
        
        OleDbCommand cmd;
        public frmEmail()
        {
            InitializeComponent();

            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT * FROM compose";
            var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtsubject.Text = dr[0].ToString();
                txtEmailDec.Text = dr[1].ToString();
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            
          # region AddFirm_SavingForm
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();
            if (txtsubject.Text.ToString() == "")
            {
                MessageBox.Show("Enter subject .....");
                txtsubject.Focus();
                return;
            }

            if (txtEmailDec.Text.ToString() == "")
            {
                MessageBox.Show("Enter content .....");
                txtEmailDec.Focus();
                return;
            }

               cmd.CommandText = "delete from compose";
               cmd.ExecuteNonQuery(); 
               cmd.CommandText = "INSERT INTO compose(subject,contect) VALUES('" + txtsubject.Text +
               "','" + txtEmailDec.Text   + "')";
               cmd.ExecuteNonQuery();
               this.txtsubject.Focus();



            #endregion
        }
    }
}
