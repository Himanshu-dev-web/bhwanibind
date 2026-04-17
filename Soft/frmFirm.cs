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
 public partial class frmFirm : Form
 {
    private OleDbCommand cmd;
    public frmFirm()
    {
        InitializeComponent();
        var con = InitializeDb.StartConnection();
        cmd = con.CreateCommand();
        # region city
        cmd.CommandText = "SELECT name FROM firm where Category='" + InitializeDb._category   +  "' ORDER BY name";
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

        lblAdd.Visible = false;
        lblCity.Visible = false;
        lblStates.Visible = false;
        txtAdd.Visible = false;
        txtCity.Visible = false;
        txtState.Visible = false;
        txtPh.Visible = false;
        txtFax.Visible = false;
        txtWeb.Visible = false;

        label3.Visible = false;
        label2.Visible = false;
        label1.Visible = false;


        if (GlobalCls.isfirm == true )
        {
            lblAdd.Visible = true;
            lblCity.Visible = true;
            lblStates.Visible = true;

            txtCity.Visible = true;
            txtState.Visible = true;  

            txtAdd.Visible = true;
            txtPh.Visible = true;
            txtFax.Visible = true;
            txtWeb.Visible = true;

            label3.Visible = true;
            label2.Visible = true;
            label1.Visible = true;
        }

        else
        {
            label7.Visible = true;
            txtFirm.Visible = true; 
        }

    }



    private void cmdExit_Click(object sender, EventArgs e)
    {
        this.Close(); 
    }
    private void cmdDelete_Click(object sender, EventArgs e)
    {
        #region delete firm
        if (txtFirm.Text.ToString() == "") { return; }
        if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "delete from firm WHERE name = '" + txtFirm.Text.ToString() + "'";
            cmd.ExecuteNonQuery();
            this.txtFirm.Text = "";
            this.txtFirm.Focus();
        }
        #endregion 
    }
    private void cmdSave_Click(object sender, EventArgs e)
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
        cmd.CommandText = "SELECT COUNT(*) FROM firm WHERE name = '" + txtFirm.Text.ToString() + "'";
        if ((int)cmd.ExecuteScalar() == 0)
        {
            cmd.CommandText = "INSERT INTO firm(name,Category,address,city,States,phone,fax,email) VALUES('" + txtFirm.Text.ToString() +
            "','" + InitializeDb._category + "','" + txtAdd.Text + "','" + txtCity.Text + "','" + txtState.Text + "','" + txtPh.Text + "','" + txtFax.Text + "','" + txtWeb.Text + "')";
            cmd.ExecuteNonQuery();
            this.txtFirm.Text = "";
            this.txtAdd.Text = "";
            this.txtCity.Text = "";
            this.txtState.Text = "";
            this.txtFirm.Focus();
            //MessageBox.Show("Record Saved ....");
           
        }
        else
        {
            cmd.CommandText = "UPDATE firm SET address= '" + txtAdd.Text +
            "',city= '" + txtCity.Text + "',states= '" + txtState.Text + "',phone='" + txtPh.Text + "',fax='" + txtFax.Text + "',email='" + txtWeb.Text + "' WHERE name = '" + txtFirm.Text + "' and Category='" + InitializeDb._category + "'";
            cmd.ExecuteNonQuery();
            //MessageBox.Show("Record updaed ....");
        }


        this.txtFirm.Text = "";
        this.txtAdd.Text = "";
        this.txtCity.Text = "";
        this.txtState.Text = "";
        this.txtPh.Text = "";
        this.txtFax.Text = "";
        this.txtWeb.Text = "";

        this.txtFirm.Focus(); 


        #endregion
    }
    private void txtFirm_Leave(object sender, EventArgs e)
    {
        var con = InitializeDb.StartConnection();
        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT * FROM firm WHERE name = '" + txtFirm.Text + "' and Category='" + InitializeDb._category   +  "'";
        OleDbDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            this.txtFirm.Text = dr["Name"].ToString();
            this.txtAdd.Text = dr["address"].ToString();
            this.txtCity.Text = dr["city"].ToString();
            this.txtState.Text = dr["states"].ToString();
            this.txtPh.Text = dr["phone"].ToString();
            this.txtFax.Text = dr["fax"].ToString();
            this.txtWeb.Text = dr["email"].ToString();


        }
    }
    private void frmFirm_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
            SendKeys.Send("{tab}");
        else if (e.KeyCode == Keys.Escape)
            this.Close(); 
    }
    private void lblCity_Click(object sender, EventArgs e){}

    private void txtFirm_TextChanged(object sender, EventArgs e)
    {

    }
}
}
