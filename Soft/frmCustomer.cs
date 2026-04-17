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
public partial class frmCustomer : Form
{
OleDbCommand cmd;
public frmCustomer()
{
    InitializeComponent();
    var con = InitializeDb.StartConnection();
    cmd = new OleDbCommand();
    cmd = con.CreateCommand();
            
          
    SetSuggestAppend(cmd);
    SetCustomerSuggest(cmd);
    addCombo();
    bind(); 
}
private void addCombo()
{
    //#region fillcombo
    //DataGridViewComboBoxColumn dgvCmb = new DataGridViewComboBoxColumn();
    //DataGrid d = new DataGrid();
    //dgvCmb.HeaderText = "Month Name";
    //dgvCmb.Items.Add("January");
    //dgvCmb.Items.Add("February");
    //dgvCmb.Items.Add("March");
    //dgvCmb.Items.Add("April");
    //dgvCmb.Items.Add("May");
    //dgvCmb.Items.Add("June");
    //dgvCmb.Items.Add("July");
    //dgvCmb.Items.Add("Augest");
    //dgvCmb.Items.Add("September");
    //dgvCmb.Items.Add("October");
    //dgvCmb.Items.Add("November");
    //dgvCmb.Items.Add("December");
    //dgvCmb.Name = "monthname";
    //dgv.Columns.Add(dgvCmb);
    //var col2 = new DataGridViewTextBoxColumn();
    //col2.HeaderText = "Days";
    //col2.Name = "days";
    //dgv.Columns.AddRange(new DataGridViewColumn[] { col2});
    //#endregion
}
public void SetSuggestAppend(OleDbCommand cmd)
{
    //var con = InitializeDb.StartConnection();
    //cmd = con.CreateCommand();
    //cmd.CommandText = "SELECT City FROM City ORDER BY City";
    //var rdr = cmd.ExecuteReader();
    //List<string> src = new List<string>();
    //while (rdr.Read())
    //{
    //    src.Add(rdr.GetString(0));
    //}
    //rdr.Close();

    //var autocomp = new AutoCompleteStringCollection();
    //autocomp.AddRange(src.ToArray());
    //txtCity.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
    //txtCity.AutoCompleteSource = AutoCompleteSource.CustomSource;
    //txtCity.AutoCompleteCustomSource = autocomp;
}
private void bind()
{
    #region bind function
    var con = InitializeDb.StartConnection();

    if(radioButton1_customer.Checked ==true)
    cmd = new OleDbCommand("Select Name,Address,City,[State],Phone,Mobile,GST,PAN,STCode,Address3,Customer_Supplier,Auto as Id from customer where Customer_Supplier='c'", con);
    else
    cmd = new OleDbCommand("Select Name,Address,City,[State],Phone,Mobile,GST,PAN,STCode,Address3,Customer_Supplier,Auto as Id from customer where Customer_Supplier='s'", con);

            OleDbDataAdapter adp = new OleDbDataAdapter();
    adp.SelectCommand = cmd;
    DataSet ds = new DataSet();

    adp.Fill(ds);
    dgv.DataSource = ds.Tables[0];
    #endregion
}
public void SetCustomerSuggest(OleDbCommand cmd)
{
    var con = InitializeDb.StartConnection();
    cmd = con.CreateCommand();
    cmd.CommandText = "SELECT Name FROM Customer ORDER BY Name";
    var rdr = cmd.ExecuteReader();
    List<string> src = new List<string>();
    while (rdr.Read())
    {
        src.Add(rdr.GetString(0));
    }
    rdr.Close();
    var autocomp = new AutoCompleteStringCollection();
    autocomp.AddRange(src.ToArray());
    txtCName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
    txtCName.AutoCompleteSource = AutoCompleteSource.CustomSource;
    txtCName.AutoCompleteCustomSource = autocomp;
}
private void clearFields()
{
    txtCName.Text = "";
    txtAddress.Text = "";
    txtGST.Text = "";
    txtPhone.Text = "";
    txtCity.Text = "";
    txtstate.Text = ""; 
    txtMobile.Text = "";
    lblId.Text = "";
    txtstCode.Text = "";
    txtPan.Text = "";
    txtaddress3.Text = "";

    txtDeli_Cust.Text = "";
    txtDeli_Add1.Text = "";
    txtDeli_Add2.Text = "";
    txtDeli_Add3.Text = "";
    txtDeli_Add4.Text = "";
    txtDeli_state.Text = "";
    txtDeli_stcode.Text = "";
    txtDeli_GST.Text = "";
    txtDeli_Pan.Text = "";
    txtRemarks.Text = "";
      

    txtCName.Focus(); 
}
private void frmCustomer_Load(object sender, EventArgs e){}
private void cmdExit_Click(object sender, EventArgs e)
{
    this.Close(); 
}
private void cmdSave_Click(object sender, EventArgs e)
{
    try
    {
    var con = InitializeDb.StartConnection();
    var cmd = con.CreateCommand();
    if (txtCName.Text.ToString() == "")
    {
        MessageBox.Show("Enter Customer Name .....");
        txtCName.Focus(); 
        return;
    }
        #region customerAdd

        var customer_supp = "";

        if (radioButton1_customer.Checked == true)
        {
           customer_supp = "c";
        }
        else
        {
           customer_supp = "s";
        }

        if (lblId.Text=="")  
        cmd.CommandText = "SELECT COUNT(*) FROM customer WHERE name = '" + txtCName.Text.ToString() + "'";
        else
        cmd.CommandText = "SELECT COUNT(*) FROM customer WHERE auto = " + lblId.Text.ToString() + "";


        if ((int)cmd.ExecuteScalar() == 0)
        {
            cmd.CommandText = "INSERT INTO Customer(Name,address,City,state,Phone,Mobile,GST,stcode," +
                "pan,address3,DelCName,DelAdd1,DelAdd2,DelAdd3,DelAdd4,DelState,DelStateCode,DelGSTIN,DelPAN,remarks,Customer_Supplier)" +
                " VALUES('" + txtCName.Text.ToString().Trim()  + "', '" +
                txtAddress.Text.ToString() + "','" + txtCity.Text.ToString() + "','" +
                txtstate.Text.ToString() + "','" + txtPhone.Text.ToString() + "', '" +
                txtMobile.Text.ToString() + "','" + txtGST.Text.ToString() + "','" + txtstCode.Text.ToString() +
                "','" + txtPan.Text.ToString() + "','" + txtaddress3.Text.ToString() + "','" +
                txtDeli_Cust.Text.ToString() + "','" + txtDeli_Add1.Text.ToString() + "','" +
                txtDeli_Add2.Text.ToString() + "','" + txtDeli_Add3.Text.ToString() + "','" +
                txtDeli_Add4.Text.ToString() + "','" + txtDeli_state.Text.ToString() + "','" + 
                txtDeli_stcode.Text.ToString() + "','" + txtDeli_GST.Text.ToString() + "','" + 
                txtDeli_Pan.Text.ToString() + "','" + txtRemarks.Text  + "','" + customer_supp + "')";
            cmd.ExecuteNonQuery();
            clearFields();
        }
        #endregion
               
        # region customerUpdate
        else
        {

            if (MessageBox.Show("This Customer Already Exist, Want to Edit ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                cmd.CommandText = "UPDATE Customer SET name='" + txtCName.Text.Trim()  + "',address= '" + txtAddress.Text +
                "',city= '" + txtCity.Text + "',[state]= '" + txtstate.Text +
                "',mobile='" + txtMobile.Text + "',phone='" + txtPhone.Text + "',gst='" + txtGST.Text + "',STCode='" + txtstCode.Text + 
                "',PAN='" + txtPan.Text + "',address3='" + txtaddress3.Text  +
                "',DelCName='" + txtDeli_Cust.Text + "',deladd1='" + txtDeli_Add1.Text +
                "',deladd2='" + txtDeli_Add2.Text + "',deladd3='" + txtDeli_Add3.Text +
                "',deladd4='" + txtDeli_Add4.Text + "',delstate='" + txtDeli_state.Text +
                "',remarks='" + txtRemarks.Text + "',DelStateCode='" + txtDeli_stcode.Text + "',DelGSTIN='" + txtDeli_GST.Text + "',DelPAN='" + txtDeli_Pan.Text +
                "',Customer_Supplier='" + customer_supp + "'  WHERE auto = " + lblId.Text.ToString() + "";
                if (cmd.ExecuteNonQuery() != 1) MessageBox.Show("Error!");



                clearFields();
            }
        }

        # endregion
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message);  
    }
}
private void txtCName_TextChanged(object sender, EventArgs e){}
void searchData()
{

    try
    {
        #region searchData
        var con = InitializeDb.StartConnection();
        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT * FROM customer WHERE name = '" + txtCName.Text.ToString() + "'";
        OleDbDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            txtCName.Text = dr["Name"].ToString();
            txtAddress.Text = dr["address"].ToString();
            txtCity.Text = dr["City"].ToString();
            txtaddress3.Text = dr["address3"].ToString(); 
            txtstate.Text = dr["state"].ToString();
            txtPhone.Text = dr["Phone"].ToString();
            txtGST.Text = dr["GST"].ToString();
            txtMobile.Text = dr["mobile"].ToString();
            txtPan.Text = dr["pan"].ToString();
            txtstCode.Text = dr["STCode"].ToString();

            //====================
            txtDeli_Cust.Text = dr["DelCName"].ToString();
            txtDeli_Add1.Text = dr["DelAdd1"].ToString();
            txtDeli_Add2.Text = dr["DelAdd2"].ToString();
            txtDeli_Add3.Text = dr["DelAdd3"].ToString();
            txtDeli_Add4.Text = dr["DelAdd4"].ToString();
            txtDeli_state.Text = dr["DelState"].ToString();
            txtDeli_stcode.Text = dr["DelStateCode"].ToString();
            txtDeli_GST.Text = dr["DelGSTIN"].ToString();
            txtDeli_Pan.Text = dr["DelPAN"].ToString();
            txtRemarks.Text = dr["remarks"].ToString();
            if (dr["Customer_Supplier"].ToString()=="c")
            {
                radioButton1_customer.Checked = true;
            }
            else
            {
                radioButton2_supplier.Checked = true;
            }
                    

            //=====================
                    lblId.Text = dr["auto"].ToString();
            dr.Close();
        }

        #endregion
    }
    catch (Exception e)
    {
        MessageBox.Show("" + e.Message);  
    }

}
private void txtCName_Leave(object sender, EventArgs e)
{
    searchData();  
}
private void frmCustomer_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
    {
        SendKeys.Send("{TAB}");
    }
}
private void cmdAdd_Click(object sender, EventArgs e)
{
    frmCity ct = new frmCity();
    ct.StartPosition = FormStartPosition.CenterScreen;
    ct.FormClosed +=new FormClosedEventHandler(ct_FormClosed);
    ct.ShowDialog(this); 
}
private void ct_FormClosed(object sender, EventArgs e)
{
    SetSuggestAppend(cmd);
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
            cmd.CommandText = "delete from Customer WHERE auto = " + lblId.Text.ToString() + "";
            cmd.ExecuteNonQuery();
            clearFields();
        }
        catch (Exception ex)
        { MessageBox.Show(ex.Message); }
    }
}
private void cmdApp_Click(object sender, EventArgs e)
{
    GlobalCls.isfirm = false ; 
    InitializeDb._category = "app";
    frmFirm fm = new frmFirm();
    fm.StartPosition = FormStartPosition.CenterScreen;
    fm.ShowDialog();
}
private void cmdRef_Click(object sender, EventArgs e)
{
    clearFields();
    bind(); 
    SetCustomerSuggest(cmd);
}
private void cmdAddPro_Click(object sender, EventArgs e)
{
    frmProduct fm = new frmProduct();
    fm.StartPosition = FormStartPosition.CenterScreen;
    fm.ShowDialog();
}
private void txtCity_TextChanged(object sender, EventArgs e)
{
    //#region searchData
    //var con = InitializeDb.StartConnection();
    //var cmd = con.CreateCommand();
    //cmd.CommandText = "SELECT States FROM city WHERE city = '" + txtCity.Text.ToString() + "'";
    //OleDbDataReader dr = cmd.ExecuteReader();
    //if (dr.Read())
    //{
    //    txtstate.Text = dr["States"].ToString();
    //    dr.Close();
    //}
    //#endregion
}
private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
{

}
private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
{
            
    txtCName.Text = dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
    txtAddress.Text = dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
    txtCity.Text = dgv.Rows[e.RowIndex].Cells[2].Value.ToString();
    txtstate.Text = dgv.Rows[e.RowIndex].Cells[3].Value.ToString();
    txtPhone.Text = dgv.Rows[e.RowIndex].Cells[4].Value.ToString();
    txtMobile.Text = dgv.Rows[e.RowIndex].Cells[5].Value.ToString();
    txtGST.Text = dgv.Rows[e.RowIndex].Cells[6].Value.ToString();
    txtPan.Text = dgv.Rows[e.RowIndex].Cells[7].Value.ToString();
    txtstCode.Text = dgv.Rows[e.RowIndex].Cells[8].Value.ToString();
    txtaddress3.Text = dgv.Rows[e.RowIndex].Cells[9].Value.ToString();

    lblId.Text = dgv.Rows[e.RowIndex].Cells[11].Value.ToString();

    searchData();

}
private void cmddelv_Click(object sender, EventArgs e)
{
    txtDeli_Cust.Text = txtCName.Text;
    txtDeli_Add1.Text = txtAddress.Text;
    txtDeli_Add2.Text = txtCity.Text;
    txtDeli_Add3.Text = txtaddress3.Text;
    txtDeli_Add4.Text = txtPhone.Text;
    txtDeli_state.Text = txtstate.Text;
    txtDeli_stcode.Text = txtstCode.Text;
            txtDeli_GST.Text = txtGST.Text;
    txtDeli_Pan.Text=txtPan.Text ;
}
private void txtDelState_KeyDown(object sender, KeyEventArgs e)
{
    //if (e.KeyCode == Keys.Enter)
    //    txtdelstcode.Focus();   
}

private void radioButton2_supplier_CheckedChanged(object sender, EventArgs e)
{
    bind();
}

private void radioButton1_customer_CheckedChanged(object sender, EventArgs e)
{
    bind();
}

}
}
