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
    public partial class frmCity : Form
    {
        private OleDbCommand cmd;
        public frmCity()
        {
            InitializeComponent();
            SetSuggest(cmd);
        }
        private void SetSuggest(OleDbCommand cmd)
        {
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            # region city
            cmd.CommandText = "SELECT City FROM City ORDER BY City";
            var rdr = cmd.ExecuteReader();
            List<string> src = new List<string>();
            while (rdr.Read())
            {
                src.Add(rdr.GetString(0));
            }
            rdr.Close();
            var autocomp = new AutoCompleteStringCollection();
            autocomp.AddRange(src.ToArray());
            txtCity.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtCity.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtCity.AutoCompleteCustomSource = autocomp;
            # endregion
            # region states_
            cmd.CommandText = "SELECT States FROM City group BY States";
            rdr = cmd.ExecuteReader();
            List<string> src1 = new List<string>();
            while (rdr.Read())
            {
                src1.Add(rdr.GetString(0));
            }
            rdr.Close();
            var autocomp1 = new AutoCompleteStringCollection();
            autocomp1.AddRange(src1.ToArray());
            txtState.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtState.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtState.AutoCompleteCustomSource = autocomp1;
            # endregion
            # region country_
            cmd.CommandText = "SELECT Country FROM City group BY Country";
            rdr = cmd.ExecuteReader();
            List<string> src2 = new List<string>();
            while (rdr.Read())
            {
                src2.Add(rdr.GetString(0));
            }
            rdr.Close();
            var autocomp2 = new AutoCompleteStringCollection();
            autocomp2.AddRange(src2.ToArray());
            txtCountry.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtCountry.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtCountry.AutoCompleteCustomSource = autocomp2;
            # endregion
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
        private void frmCity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            # region customerAdd
            var con = InitializeDb.StartConnection();
            var cmd = con.CreateCommand();
            if (txtCity.Text.ToString() == "")
            {
                MessageBox.Show("Enter Customer Name .....");
                txtCity.Focus();
                return;
            }
           cmd.CommandText = "SELECT COUNT(*) FROM CITY WHERE CITY = '" + txtCity.Text.ToString() + "'";
            if ((int)cmd.ExecuteScalar() == 0)
            {
                cmd.CommandText = "INSERT INTO city(city,states,country) VALUES('" + txtCity.Text.ToString() + "', '" +
                                     txtState.Text.ToString() + "','" + txtCountry.Text.ToString() + "')";
                cmd.ExecuteNonQuery();
                this.txtCity.Text = "";
                this.txtState.Text = "";
                this.txtCountry.Text = "";
                this.txtCity.Focus(); 
                //MessageBox.Show("Record Saved ....");
            }
            else
            {

                if (MessageBox.Show("This City Already Exist, Want to Edit ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    cmd.CommandText = "UPDATE City SET States= '" + txtState.Text + "',Country='" + txtCountry.Text  + "'  WHERE city = '" + txtCity.Text.ToString() + "'";
                    if (cmd.ExecuteNonQuery() != 1) MessageBox.Show("Error!");
                    this.txtCity.Text = "";
                    this.txtState.Text = "";
                    this.txtCountry.Text = "";
                    this.txtCity.Focus(); 
                }
            }
            # endregion
            frmCustomer frmc = new frmCustomer();
            
         
        }
        private void txtCity_Leave(object sender, EventArgs e)
        {
            #region fatchCity
            if (txtCity.Text.ToString() != "")
            {
                var con = InitializeDb.StartConnection();
                cmd = con.CreateCommand();

                cmd.CommandText = "SELECT * FROM city WHERE city = '" + txtCity.Text.ToString() + "'";
                OleDbDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    this.txtCity.Text = dr["city"].ToString();
                    this.txtState.Text = dr["states"].ToString();
                    this.txtCountry.Text = dr["Country"].ToString();
                    dr.Close();
                }
            }

            #endregion
        }
        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (txtCity.Text.ToString() == "") { return; }
            if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var con = InitializeDb.StartConnection();
                cmd = con.CreateCommand();
                cmd.CommandText = "delete from City WHERE city = '" + txtCity.Text.ToString() + "'";
                cmd.ExecuteNonQuery();
                this.txtCity.Text = "";
                this.txtState.Text = "";
                this.txtCountry.Text = "";
                this.txtCity.Focus();
            }
        }
    }
}
