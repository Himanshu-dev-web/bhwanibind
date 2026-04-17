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
public partial class frmDeliveryNote : Form
{
OleDbCommand cmd;

public frmDeliveryNote()
{
InitializeComponent();

txtinvdate.Text = DateTime.Now.ToString("dd/MM/yyyy");
txtpodate.Text = DateTime.Now.ToString("dd/MM/yyyy");
txtGRDate.Text = DateTime.Now.ToString("dd/MM/yyyy");


addCombo();
SetParty(cmd);
addTrans();

}
void addTrans()
{
var con = InitializeDb.StartConnection();
cmd = con.CreateCommand();
cmd.CommandText = "SELECT Name FROM Transport ORDER BY Name";
var rdr = cmd.ExecuteReader();
//cboTarifinst.Items.Clear();
while (rdr.Read())
{
  //  cboTarifinst.Items.Add(rdr.GetString(0));
    cboRisk.Items.Add(rdr.GetString(0));
}
rdr.Close();
}
public void SetParty(OleDbCommand cmd)
{
var con = InitializeDb.StartConnection();
cmd = con.CreateCommand();
cmd.CommandText = "SELECT name FROM Customer where Customer_Supplier='c' ORDER BY name";
var rdr = cmd.ExecuteReader();
List<string> src = new List<string>();
while (rdr.Read())
{
    src.Add(rdr.GetString(0));
}
rdr.Close();
var autocomp = new AutoCompleteStringCollection();
autocomp.AddRange(src.ToArray());

txtName_billto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
txtName_billto.AutoCompleteSource = AutoCompleteSource.CustomSource;
txtName_billto.AutoCompleteCustomSource = autocomp;
txtName_Shippto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
txtName_Shippto.AutoCompleteSource = AutoCompleteSource.CustomSource;
txtName_Shippto.AutoCompleteCustomSource = autocomp;
}
void o_FormClosed(object sender, FormClosedEventArgs e)
{
    if (GlobalCls._variable1 != "")
    {
        DataGridViewRow selectedRow = new DataGridViewRow();
        var index = dgv.SelectedCells[0].OwningRow.Index;
        var clname = dgv.Columns[dgv.CurrentCell.ColumnIndex].Index;
        int i = dgv.CurrentCell.ColumnIndex;
        int j = dgv.CurrentRow.Index - 1;

        //update persion wise===========================================================
        dgv.Rows[index].Cells[0].Value = GlobalCls._variable1;
        dgv.Rows[index].Cells[1].Value = "-";
        dgv.Rows[index].Cells[6].Value = GlobalCls._variable3;
        
       
        GlobalCls._variable1 = "";
        GlobalCls._variable2 = "";
        GlobalCls._variable3 = "";
        GlobalCls._variable4 = "";
        
    }
}
void ct_FormClosed(object sender, FormClosedEventArgs e)
{
   addTrans();
}
private void addCombo()
{
    #region fillcombo
    //dgv.Rows.Clear();

    DataGridViewComboBoxColumn dgvCmb = new DataGridViewComboBoxColumn();
    DataGrid d = new DataGrid();
    dgvCmb.HeaderText = "ProductName";
    var con = InitializeDb.StartConnection();

    //---------------------------------------

    //---------------------------------------
    cboUnit1.Items.Clear();  
    cmd = con.CreateCommand();
    cmd.CommandText = "SELECT * FROM ItemHead1 ORDER BY ItemHead";
    var rdr = cmd.ExecuteReader();
    while (rdr.Read())
    {
        cboUnit1.Items.Add(rdr.GetString(0));
    }
    rdr.Close();

    cboUnit2.Items.Clear();
    cmd = con.CreateCommand();
    cmd.CommandText = "SELECT * FROM ItemHead2 ORDER BY ItemHead";
    rdr = cmd.ExecuteReader();
    while (rdr.Read())
    {
        cboUnit2.Items.Add(rdr.GetString(0));
    }
    rdr.Close();



    var col1 = new DataGridViewTextBoxColumn();
    col1.HeaderText = "Description of Goods";
    col1.Name = "DescriptionofGoods";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col1 });
    //dgv.Columns["DescriptionofGoods"].ReadOnly = true;

    var col2 = new DataGridViewTextBoxColumn();
    col2.HeaderText = "ItemCode";
    col2.Name = "ItemCode";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col2 });
    dgv.Columns["ItemCode"].Visible = false;

    var col3 = new DataGridViewTextBoxColumn();
    col3.HeaderText = "Packet";
    col3.Name = "Packet";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col3 });
    dgv.Columns["Packet"].Visible = true;

    var col4 = new DataGridViewTextBoxColumn();
    col4.HeaderText = "Pc.";
    col4.Name = "Pc.";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col4 });
    dgv.Columns["Pc."].Visible  = true;

    var col5 = new DataGridViewTextBoxColumn();
    col5.HeaderText = "Loose Pieces";
    col5.Name = "LoosePieces";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col5 });
    dgv.Columns["LoosePieces"].Visible = true;
    

    var col6 = new DataGridViewTextBoxColumn();
    col6.HeaderText = "Quantity";
    col6.Name = "Quantity";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col6 });
    dgv.Columns["Quantity"].Visible = true;

    var col7 = new DataGridViewTextBoxColumn();
    col7.HeaderText = "Rate";
    col7.Name = "Rate";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col7 });
    col7.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
    col7.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

    var col8 = new DataGridViewTextBoxColumn();
    col8.HeaderText = "Amount(Rs.)";
    col8.Name = "Amount";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col8 });
    col8.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
    col8.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;





    dgv.Columns[0].Width = 300;
    dgv.Columns[1].Width = 110;
    dgv.Columns[2].Width = 110;
    dgv.Columns[3].Width = 110;
    dgv.Columns[4].Width = 80;
    dgv.Columns[5].Width = 100;
    dgv.Columns[6].Width = 105;
    dgv.Columns[7].Width = 100;
 
    #endregion
}
private void cmdExit_Click(object sender, EventArgs e)
{
this.Close(); 
}
private void txtName_billto_Leave(object sender, EventArgs e)
{
    #region searchData
    try
    {
        var con = InitializeDb.StartConnection();
        var cmd = con.CreateCommand();

        cmd.CommandText = "SELECT * FROM Customer where name = '" + txtName_billto.Text.ToString() + "'";
        OleDbDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            txtStateCode_billto.Text = dr["stcode"].ToString();
            txtState_billto.Text = dr["state"].ToString();
            txtGST_billto.Text = dr["gst"].ToString();
            txtAddress_billto.Text = dr["address"].ToString();
            txtAddress2_billto.Text = dr["City"].ToString();
            txtAddress3_billto.Text = dr["address3"].ToString();
            txtAddress4_billto.Text = dr["phone"].ToString();
            txtpan.Text = dr["pan"].ToString();

            txtName_Shippto.Text = dr["DelCName"].ToString();
            txtAddress_Shippto.Text = dr["DelAdd1"].ToString();
            txtAddress2_Shippto.Text = dr["DelAdd2"].ToString();
            txtAddress3_Shippto.Text = dr["DelAdd3"].ToString();
            //txtAddress4_Shippto.Text = dr["DelAdd4"].ToString();
            txtState_shippto.Text = dr["DelState"].ToString();
            txtStateCode_shippto.Text = dr["DelStateCode"].ToString();
            txtGST_Shippto.Text = dr["DelGSTIN"].ToString();
            txtPAN_Shippto.Text = dr["DelPAN"].ToString();


            dr.Close();
        }
    }
    catch (Exception ex1)
    { MessageBox.Show(ex1.Message); }

    #endregion
}
//private void txtName_Shippto_Leave(object sender, EventArgs e)
//{
//    #region searchData
//    try
//    {
//        var con = InitializeDb.StartConnection();
//        var cmd = con.CreateCommand();
//        cmd.CommandText = "SELECT Name,Address,City as address2,address3,GST,[State],PAN,STCode FROM Customer where name = '" + txtName_Shippto.Text.ToString() + "'";
//        OleDbDataReader dr = cmd.ExecuteReader();
//        if (dr.Read())
//        {
//            txtStateCode_shippto.Text = dr["stcode"].ToString();
//            txtState_shippto.Text = dr["state"].ToString();
//            txtGST_Shippto.Text = dr["gst"].ToString();
//            txtAddress_Shippto.Text = dr["address"].ToString();
//            txtAddress2_Shippto.Text = dr["address2"].ToString();
//            txtAddress3_Shippto.Text = dr["address3"].ToString();

//            dr.Close();
//        }
//    }
//    catch (Exception ex1)
//    { MessageBox.Show(ex1.Message); }

//    #endregion
//}
void search_FormClosed(object sender, FormClosedEventArgs e)
{
    if (GlobalCls._variable1 != "")
    {
        txtInvNo.Text = GlobalCls._variable1;
        GlobalCls._variable1 = "";
        if (txtInvNo.Text != "")
                SendKeys.Send("{tab}");
    }
}
private void txtInvNo_KeyDown(object sender, KeyEventArgs e)
{

if (e.KeyCode ==  Keys.Enter)
    SendKeys.Send("{tab}");



}
private void txtinvdate_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");
}
private void txtPONo_KeyDown(object sender, KeyEventArgs e)
{
            if (e.KeyCode == Keys.Enter)
                txtAddress4_Shippto.Focus(); 
}
private void txtpodate_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
    SendKeys.Send("{tab}");
}
private void txtGrNo_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
    SendKeys.Send("{tab}");
}
private void txtGRDate_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
    SendKeys.Send("{tab}");
}
private void cboTarifinst_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
SendKeys.Send("{tab}");
}
private void txtName_billto_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
    SendKeys.Send("{tab}");
}
private void txtName_Shippto_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
SendKeys.Send("{tab}");
}
private void dgv_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.F2)
    {
        e.Handled = true;
        dgv.Focus();
        feerecpt_searching d = new feerecpt_searching("ItemMaster");
        d.FormClosed += new FormClosedEventHandler(o_FormClosed);
        d.ShowDialog(this);
    }


    if (e.KeyCode == Keys.Delete)
        dgv.Rows.RemoveAt(dgv.CurrentRow.Index);

    if (e.KeyCode == Keys.Enter)
    {
       if (dgv.CurrentCell.ColumnIndex<=6)
                SendKeys.Send("{up}");

        if (dgv.ColumnCount - 1 == dgv.CurrentCell.ColumnIndex)
        {
            SendKeys.Send("{home}");
        }
        else
        {
            SendKeys.Send("{right}");
        }
    }
 

}
private void dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
{
       //txtInvNo.Text = GlobalCls._variable1;
       var index = e.RowIndex;

     
       
       var a1=0.0;
       var a2=0.0;
       var q1 = 0;
       var q2 = 0;
       var q3 = 0;


            if (dgv.Rows[index].Cells[2].Value != null &&
           !string.IsNullOrWhiteSpace(dgv.Rows[index].Cells[2].Value.ToString()))
            {
                q1 = Convert.ToInt32(dgv.Rows[index].Cells[2].Value);
            }



            if (dgv.Rows[index].Cells[3].Value != null &&
             !string.IsNullOrWhiteSpace(dgv.Rows[index].Cells[3].Value.ToString()))
            {
                q2 = Convert.ToInt32(dgv.Rows[index].Cells[3].Value);
            }

            if (dgv.Rows[index].Cells[4].Value != null &&
           !string.IsNullOrWhiteSpace(dgv.Rows[index].Cells[4].Value.ToString()))
            {
                q3 = Convert.ToInt32(dgv.Rows[index].Cells[4].Value);
            }




            dgv.Rows[index].Cells[5].Value = ((q1 * q2) + q3);





       //if (dgv.Rows[index].Cells[4].Value !=null)
       //a1 = Convert.ToInt32(dgv.Rows[index].Cells[4].Value);

       if (dgv.Rows[index].Cells[5].Value != null &&
         !string.IsNullOrWhiteSpace(dgv.Rows[index].Cells[5].Value.ToString()))
            {
                a1 = Convert.ToInt32(dgv.Rows[index].Cells[5].Value);
            }

            //if (dgv.Rows[index].Cells[6].Value != null)
        if (dgv.Rows[index].Cells[6].Value != null &&
        !string.IsNullOrWhiteSpace(dgv.Rows[index].Cells[6].Value.ToString()))
                a2 = Convert.ToDouble(dgv.Rows[index].Cells[6].Value);
       dgv.Rows[index].Cells[7].Value = a1 * a2;



    if (dgv.ColumnCount - 1 == e.ColumnIndex)
    {
        SendKeys.Send("{home}");
    }
    else
    {
        SendKeys.Send("{up}");
        SendKeys.Send("{right}");

    }
    total();
}
public void total()
{
            
    try
    {

        double amt = 0.0;
                



        foreach (DataGridViewRow row in dgv.Rows)
        {
            if (row.Cells[7].Value != null)
            {
                if (Convert.ToDouble(row.Cells[7].Value.ToString()) > 0)
                {
                           
                    amt = amt + Convert.ToDouble(row.Cells[7].Value.ToString());
                            
                }
            }
        }

        //------------------------

        txtAmt.Text = Math.Round(amt, 2).ToString();
                



    }
    catch (Exception ex1)
    {
        MessageBox.Show(ex1.Message);
    }

}
 private void dgv_KeyUp(object sender, KeyEventArgs e)
{
}
private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
{

}
public int maxValues()
{
    int x1 = 1;
    var con = InitializeDb.StartConnection();
    cmd = new OleDbCommand("select max(InvoiceNo) from Order_", con);
    OleDbDataReader rdr = cmd.ExecuteReader();
    if (rdr.Read())
    {
        if (rdr.GetValue(0) != DBNull.Value)
        {
            x1 = int.Parse(rdr[0].ToString()) + 1;
        }
    }
    rdr.Close();
    return x1;

}
public void clearf()
{
    var i = maxValues();
    txtInvNo.Text = i.ToString(); 

    txtAmt.Text = "0";
    //txtInvNo.Text = "";
    txtPONo.Text = "";
    txtGrNo.Text = ""; 

    txtName_billto.Text = "";
    txtAddress_billto.Text = "";
    txtGST_billto.Text = "";
    txtState_billto.Text = "";
    txtStateCode_billto.Text = "";

    txtName_Shippto.Text = "";
    txtAddress_Shippto.Text = "";
    txtGST_Shippto.Text = "";
    txtState_shippto.Text = "";
    txtStateCode_shippto.Text = "";
    cboRisk.Text = "";
    txtAddress2_billto.Text = "";
    txtAddress3_billto.Text="";

    txtAddress3_Shippto.Text = "";
    txtAddress2_Shippto.Text = "";

    txtAddress4_Shippto.Text = "";
    txtAddress4_billto.Text = "";
    txtpan.Text = "";
    cboUnit1.Text = "";
    cboUnit2.Text = "";
    txtPAN_Shippto.Text = "";

    txtinvdate.Text = DateTime.Now.ToString("dd/MM/yyyy");
    txtpodate.Text = DateTime.Now.ToString("dd/MM/yyyy");
    txtGRDate.Text = DateTime.Now.ToString("dd/MM/yyyy");



    dgv.Rows.Clear();
    //addCombo();
    txtInvNo.Focus();
}
private void search_data()
{
    #region searchData
    var con = InitializeDb.StartConnection();
    var cmd = con.CreateCommand();

    try
    {

        cmd.CommandText = "select" +
        " * from order_ WHERE InvoiceNo = " + txtInvNo.Text + "";
        OleDbDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {

            txtInvNo.Text = dr["InvoiceNo"].ToString();
            txtinvdate.Text = dr["InvoiceDate"].ToString();

            txtPONo.Text = dr["OrderNo"].ToString();
            txtpodate.Text = dr["OrderDate"].ToString();

            txtGrNo.Text = dr["GRNo"].ToString();
            txtGRDate.Text = dr["GRDate"].ToString();
            cboRisk.Text = dr["TInstruction"].ToString();  
          
            txtName_billto.Text = dr["Name_BillTo"].ToString();
            txtAddress_billto.Text = dr["Address_BillTo"].ToString();
            txtAddress2_billto.Text = dr["Address2_billTo"].ToString();
            txtAddress3_billto.Text = dr["Address3_billTo"].ToString();
            txtAddress4_billto.Text = dr["Address4_billTo"].ToString();

            txtGST_billto.Text = dr["GST_BillTo"].ToString();
            txtpan.Text = dr["PAN_BillTo"].ToString();
            txtState_billto.Text = dr["State_BillTo"].ToString();
            txtStateCode_billto.Text = dr["StateCode_BillTo"].ToString();


            txtName_Shippto.Text = dr["Name_ShippTo"].ToString();
            txtAddress_Shippto.Text = dr["Address_ShippTo"].ToString();
            txtAddress2_Shippto.Text = dr["Address2_ShippTo"].ToString();
            txtAddress3_Shippto.Text = dr["Address3_ShippTo"].ToString();
            txtAddress4_Shippto.Text = dr["Address4_ShippTo"].ToString();
            txtGST_Shippto.Text = dr["GST_ShippTo"].ToString();
            txtPAN_Shippto.Text = dr["PAN_ShippTo"].ToString();
            txtState_shippto.Text = dr["State_ShippTo"].ToString();
            txtStateCode_shippto.Text = dr["StateCode_ShippTo"].ToString();

            cboUnit1.Text = dr["Unit1"].ToString();
            cboUnit2.Text = dr["Unit2"].ToString(); 


        }
        dr.Close();

    #endregion
        //------------------------------------------------------------------
        string[] row;
        dgv.Rows.Clear();

        cmd.CommandText = "SELECT invoiceno,DesGoods,itemcode,size_,color_," +
        "NoofCoil,NoofBox,QtyEachCoil,TotalQty FROM OrderDet  where InvoiceNo=" + txtInvNo.Text + "";
        dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            row = new string[] { dr["DesGoods"].ToString(), dr["itemcode"].ToString(), dr["size_"].ToString(), dr["Color_"].ToString(), dr["NoofBox"].ToString(), dr["NoofCoil"].ToString(), dr["QtyEachCoil"].ToString(), dr["TotalQty"].ToString()};
            dgv.Rows.Add(row);
        }
        dr.Close();
        total();
    }
    catch (Exception ex1)
    {
        MessageBox.Show(ex1.Message);
    }

}
private void cmdSave_Click(object sender, EventArgs e)
{
    try
    {


        var con = InitializeDb.StartConnection();
        var cmd = con.CreateCommand();
        # region validate
        if (txtInvNo.Text.ToString() == "")
        {
            MessageBox.Show("Enter Slip No .....");
            txtInvNo.Focus();
            return;
        }

        //if (txtPONo.Text.ToString() == "")
        //{
        //    MessageBox.Show("Enter Order No.....");
        //    txtPONo.Focus();
        //    return;
        //}

        //if (txtGrNo.Text.ToString() == "")
        //{
        //    MessageBox.Show("Enter Gr. No ....");
        //    txtGrNo.Focus();
        //    return;
        //}

        #endregion validDate

        # region billAdd
     
        cmd.CommandText = "SELECT COUNT(*) FROM Order_ WHERE InvoiceNo = " + txtInvNo.Text + "";
        if ((int)cmd.ExecuteScalar() > 0)
        {
            if (MessageBox.Show("Want to Edit ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                cmd.CommandText = "delete from Order_ WHERE InvoiceNo = " + txtInvNo.Text + "";
                cmd.ExecuteScalar();
                cmd.CommandText = "delete from Orderdet WHERE InvoiceNo = " + txtInvNo.Text + "";
                cmd.ExecuteScalar();
            }
            else
            {
                return; 
            }
        }

        cmd.CommandText = "INSERT INTO Order_(InvoiceNo,InvoiceDate,OrderNo,OrderDate," +
            "GrNo,GrDate,Name_BillTo," +
            "Address_BillTo,GST_BillTo,PAN_BillTo,State_BillTo,StateCode_BillTo,Name_ShippTo," +
            "Address_ShippTo,GST_ShippTo,PAN_ShippTo,State_ShippTo,StateCode_ShippTo,TInstruction,Address2_billTo,Address3_billTo,Address2_ShippTo,Address3_ShippTo" +
            ",Address4_ShippTo,Address4_billTo,Unit1,Unit2" +
            ") VALUES(" +
            txtInvNo.Text + ", '" + txtinvdate.Text  +
            "','" + txtPONo.Text + "', '" + txtpodate.Text + 
            "','" + txtGrNo.Text + "', '" + txtGRDate.Text + 
            "','" + txtName_billto.Text + "','" + txtAddress_billto.Text +
            "','" + txtGST_billto.Text + "','" + txtpan.Text + "', '" + txtState_billto.Text + "','" + txtStateCode_billto.Text +
            "','" + txtName_Shippto.Text + "', '" + txtAddress_Shippto.Text + "','" + txtGST_Shippto.Text + "','" + txtPAN_Shippto.Text +
            "','" + txtState_shippto.Text + "', '" + txtStateCode_shippto.Text +
            "','" + cboRisk.Text + "','" + txtAddress2_billto.Text + "','" + txtAddress3_billto.Text +
            "','" + txtAddress2_Shippto.Text + "','" + txtAddress3_Shippto.Text + "','" +
            txtAddress4_Shippto.Text + "','" + txtAddress4_billto.Text + "','" + cboUnit1.Text + "','" + cboUnit2.Text + "')";
        cmd.ExecuteNonQuery();


                ////================================================================

         var con1 = InitializeDb.StartConnection();
         var cmd1 = con1.CreateCommand();

        foreach (DataGridViewRow row in dgv.Rows)
        {
            if (row.Cells[0].Value != null)
            {

                cmd1.CommandText = "insert into OrderDet(InvoiceNo,DesGoods," +
                    "NoofCoil,QtyEachCoil,TotalQty,Size_,color_,NoofBox) " +
                    " values(" + txtInvNo.Text +
                    ",'" + row.Cells[0].Value.ToString() + 
                    "','" + row.Cells[5].Value.ToString() + 
                    "','" + row.Cells[6].Value.ToString() + "','" + row.Cells[7].Value.ToString() +
                    "','" + row.Cells[2].Value.ToString() + "','" + row.Cells[3].Value.ToString() +
                    "','" + row.Cells[4].Value.ToString() + "')";
                cmd1.ExecuteNonQuery();
            }


        }
        //================================================================


        MessageBox.Show("Bill Saved  ... ");

        #endregion
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message);
    }

}
private void txtInvNo_Leave(object sender, EventArgs e)
{
    search_data();
}
private void cmdRef_Click(object sender, EventArgs e)
{
    clearf();
}
private void cmdPrint_Click(object sender, EventArgs e)
{
    CR_show cr = new CR_show();
    cr.case_condtion = "dnote";
    cr.where_condtion = txtInvNo.Text.ToString();

    if (txtInvNo.Text != "")
    {
        Cursor.Current = Cursors.WaitCursor;
        cr.Show();
        Cursor.Current = Cursors.Default;
    }
}
private void button1_Click(object sender, EventArgs e)
{
    CR_show cr = new CR_show();
    cr.case_condtion = "packing";
    cr.where_condtion = txtInvNo.Text.ToString();

    if (txtInvNo.Text != "")
    {
        Cursor.Current = Cursors.WaitCursor;
        cr.Show();
        Cursor.Current = Cursors.Default;
    }
}
private void cmdDelete_Click(object sender, EventArgs e)
{
    if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
    {
        cmd.CommandText = "delete from order_ where InvoiceNo=" + txtInvNo.Text + "";
        cmd.ExecuteNonQuery();

        cmd.CommandText = "delete from orderdet where InvoiceNo=" + txtInvNo.Text + "";
        cmd.ExecuteNonQuery();
        clearf();
    }

}
private void cboRisk_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");
}
private void cmdAdd_Click(object sender, EventArgs e)
{
    frmTransPorter ct = new frmTransPorter();
    ct.StartPosition = FormStartPosition.CenterScreen;
    ct.FormClosed += new FormClosedEventHandler(ct_FormClosed);
    ct.ShowDialog(this); 
}
private void txtinvdate_KeyDown_1(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");
}
private void txtpodate_KeyDown_1(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");
}
private void txtGRDate_KeyDown_1(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");

}

private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
{

}

private void txtName_billto_TextChanged(object sender, EventArgs e)
{

}

private void textBox1_TextChanged(object sender, EventArgs e)
{

}

private void txtInvNo_TextChanged(object sender, EventArgs e)
{

}

private void frmDeliveryNote_Load(object sender, EventArgs e)
{
        var i = maxValues();
        txtInvNo.Text = i.ToString();
 }

        private void cboRisk_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void fillitem(AutoCompleteStringCollection data, string bookcode)
        {
            #region fillcombo

            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            List<string> src = new List<string>();

            //  if (bookcode == "bookcode")
            //     cmd.CommandText = "SELECT BookCode FROM ItemMaster ORDER BY bookcode";
            //  else if (bookcode == "bookName")
            cmd.CommandText = "SELECT ItemName FROM ItemMaster ORDER BY ItemName";

            var rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                src.Add(rdr.GetString(0));
            }
            rdr.Close();
            //---------------------------------------
            data.AddRange(src.ToArray());

            #endregion
        }
        private void dgv_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                string header = "";
                if (dgv.CurrentCell.ColumnIndex == 0)
                    header = dgv.Columns[0].Name;



                if (header.Equals("DescriptionofGoods"))
                {
                    TextBox auto = e.Control as TextBox;
                    if (auto != null)
                    {
                        auto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        auto.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        AutoCompleteStringCollection data = new AutoCompleteStringCollection();
                        fillitem(data, "bookcode");
                        auto.AutoCompleteCustomSource = data;
                    }
                }

                else
                {
                    TextBox auto = e.Control as TextBox;
                    auto.AutoCompleteCustomSource = null;
                }
            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.Message);
            }
        }

        private void cmdSearch_Click(object sender, EventArgs e)
        {
                this.txtInvNo.Focus();
                feerecpt_searching d = new feerecpt_searching("order_");
                d.FormClosed += new FormClosedEventHandler(search_FormClosed);
                d.ShowDialog(this);
            

        }

        private void txtAddress4_Shippto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtGrNo.Focus();
        }
    }
}
