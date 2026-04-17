using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb ;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace Soft
{
 public partial class frmMain : Form
 {
 OleDbCommand cmd;

 private int childFormNumber = 0;
 public frmMain()
 {
    InitializeComponent();
    var con = InitializeDb.StartConnection();
    //===========================================
    #region create table
    //============================================
    try
    {
        cmd = new OleDbCommand("alter table sale ADD  PODate nvarchar(20),GRDate nvarchar(20)", con);
        cmd.ExecuteNonQuery();
    }
    catch { }
 

    try
    {
        cmd = new OleDbCommand("alter table sale ADD  Address2_BillTo nvarchar(100)", con);
        cmd.ExecuteNonQuery();
        cmd = new OleDbCommand("alter table sale ADD Address3_BillTo nvarchar(100)", con);
        cmd.ExecuteNonQuery();
        cmd = new OleDbCommand("alter table sale ADD Address2_ShippTo nvarchar(100)", con);
        cmd.ExecuteNonQuery();
        cmd = new OleDbCommand("alter table sale ADD Address3_ShippTo nvarchar(100) ", con);
        cmd.ExecuteNonQuery();
    }
    catch { }


    try
    {
        cmd = new OleDbCommand("alter table order_ ADD  Address2_BillTo nvarchar(100)", con);
        cmd.ExecuteNonQuery();
        cmd = new OleDbCommand("alter table Order_ ADD Address3_BillTo nvarchar(100)", con);
        cmd.ExecuteNonQuery();
        cmd = new OleDbCommand("alter table Order_ ADD Address2_ShippTo nvarchar(100)", con);
        cmd.ExecuteNonQuery();
        
        cmd = new OleDbCommand("alter table Order_ ADD Address3_ShippTo nvarchar(100)", con);
        cmd.ExecuteNonQuery();

    }
    catch { }

   

    try
    {
        cmd = new OleDbCommand("alter table Customer ADD  address3 nvarchar(100)", con);
        cmd.ExecuteNonQuery();
    }
    catch { }

    //============================================ 
    try
    {
       cmd = new OleDbCommand("alter table setup1 ADD  bank nvarchar(50),cm1 nvarchar(30),cm2 nvarchar(30)", con);
       cmd.ExecuteNonQuery();
    }catch { }

     
     try
     {
         cmd = new OleDbCommand("alter table sale ADD remarks nvarchar(100)", con);
         cmd.ExecuteNonQuery();
         cmd = new OleDbCommand("alter table sale_s ADD remarks nvarchar(100)", con);
         cmd.ExecuteNonQuery();
     }
     catch { }



     try
     {
         cmd = new OleDbCommand("alter table setup1 ADD  multitax nvarchar(5)", con);
         cmd.ExecuteNonQuery();
     }
     catch { }


     try
    {
        cmd = new OleDbCommand("CREATE TABLE UnitName(Name char(10), PRIMARY KEY (name));", con);
       cmd.ExecuteNonQuery();
    }
    catch { };

     try
     {
         cmd = new OleDbCommand("alter table ItemMaster ADD HSNCode nvarchar(10)", con);
         cmd.ExecuteNonQuery();
     }
     catch { };

     try
     {
         cmd = new OleDbCommand("alter table ItemMaster ADD GSTRate nvarchar(5)", con);
         cmd.ExecuteNonQuery();
     }
     catch { };



     try
     {
         string[] strArray = new string[] 
         {  
         "Mtrs",  
         "Nos.",  
         "Kg.",  
         "Bundles",  
         "Pc."  
         };

         //Read array items using foreach loop  
         foreach (string str in strArray)
         {
              cmd = new OleDbCommand("insert into UnitName(Name) values('" + str + "')", con);
             cmd.ExecuteNonQuery();
         }
     }
     catch { };


    #endregion
    //===========================================
   

    frmLogin fc = new frmLogin();
    fc.StartPosition = FormStartPosition.CenterScreen;
    fc.ShowDialog();
    menuList();
 }
 private void menuList()
 {
     //if (GlobalCls.Cname == "TONK & ASSOCIATES (P) LTD.")
     //{
         //itemMasterColorSizeToolStripMenuItem.Visible = true;
         deliveryNoteToolStripMenuItem.Visible = true;
         deliveryNoteToolStripMenuItem.Visible = true;

         //saleInvoiceToolStripMenuItem.Visible = true ;
         //challanToolStripMenuItem.Visible = false;
         //purchaseFormToolStripMenuItem.Visible = true;
         //performaInvoiceToolStripMenuItem.Visible = false;
         //billOfSupplyToolStripMenuItem.Visible = true ; 
     //}
     //else
     //{
     //    itemMasterColorSizeToolStripMenuItem.Visible = false;
     //     deliveryNoteToolStripMenuItem.Visible = false ;
      //    deliveryNoteToolStripMenuItem.Visible = false;
     //    saleInvoiceToolStripMenuItem.Visible = true ;
     //    challanToolStripMenuItem.Visible = true ;
     //    purchaseFormToolStripMenuItem.Visible = true;
     //    performaInvoiceToolStripMenuItem.Visible = true;
     //    billOfSupplyToolStripMenuItem.Visible = false ; 
     //}
 }
 private void ShowNewForm(object sender, EventArgs e)
 {
   Form childForm = new Form();
   childForm.MdiParent = this;
   childForm.Text = "Window " + childFormNumber++;
   childForm.Show();
}
 private bool CreateSingleInstance(Type t)
{
    foreach (Form frm in this.MdiChildren)
    {
        if (frm.GetType() == t)
        {
            frm.Activate();
            return true;
        }
}
 return false;
}
 private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
{
   this.Close();
}
 private void menuCustomer_Click(object sender, EventArgs e)
{
    if (!CreateSingleInstance(typeof(frmCustomer)))
    {
        frmCustomer fc = new frmCustomer();
        fc.MdiParent = this;
        fc.StartPosition = FormStartPosition.CenterScreen;
        fc.Show();
    }
}
 private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
{
    foreach (Form childForm in MdiChildren)
    {
        childForm.Close();
    }
}
 private void frmMain_Load(object sender, EventArgs e)
{

this.Text = "Billing Software (GST)                             User Name   -  " + GlobalCls._username;  
foreach (Control control in this.Controls)
{
    MdiClient client = control as MdiClient;
    if (!(client == null))
    {
        client.BackColor = Color.Wheat;
        break;
    }
}

    var con = InitializeDb.StartConnection();
    cmd = new OleDbCommand("select yarfrom from setup1", con);
    OleDbDataReader rdr1 = cmd.ExecuteReader();
    if (rdr1.Read())
    {
        GlobalCls.fdate = Convert.ToDateTime(rdr1["yarfrom"].ToString());
       
    }
    rdr1.Close();


 }
 private void productMasterToolStripMenuItem_Click(object sender, EventArgs e)
{
    if (!CreateSingleInstance(typeof(frmProduct)))
    {
        frmProduct pr = new frmProduct();
        pr.MdiParent = this;
        pr.StartPosition = FormStartPosition.CenterScreen;
        pr.Show();
    }
}
 private void dataFilter_Click(object sender, EventArgs e)
{
    if (!CreateSingleInstance(typeof(frmFilter)))
    {
        frmFilter fl = new frmFilter();
        fl.MdiParent = this;
        fl.StartPosition = FormStartPosition.CenterScreen;
        fl.Show();
    }
}
 private void aToolStripMenuItem_Click(object sender, EventArgs e)
 {
    
 }
 private void itemMasterToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmItem)))
     {
         frmItem pr = new frmItem();
         pr.MdiParent = this;
         pr.StartPosition = FormStartPosition.CenterScreen;
         pr.Show();
     }
 }
 private void invoiceCreationToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmSale)))
     {
         frmSale pr = new frmSale();
         pr.MdiParent = this;
         pr.StartPosition = FormStartPosition.CenterScreen;
         pr.Show();
     }
 }
 private void saleInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmSaleRCharge)))
     {
         frmSaleRCharge pr = new frmSaleRCharge();
         pr.MdiParent = this;
         pr.StartPosition = FormStartPosition.CenterScreen;
         pr.Show();
     }
 }
 private void challanToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmChallan)))
     {
         frmChallan pr = new frmChallan();
         pr.MdiParent = this;
         pr.StartPosition = FormStartPosition.CenterScreen;
         pr.Show();
     }
 }
 private void exitSoftwareToolStripMenuItem_Click(object sender, EventArgs e)
 {
     this.Close(); 
 }
 private void saleRegisteToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmSaleRpt)))
     {
         frmSaleRpt pr = new frmSaleRpt();
         pr.MdiParent = this;
         pr.StartPosition = FormStartPosition.CenterScreen;
         pr.Show();
     }
 }
 private void refundVoucherToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmRefund)))
     {
         frmRefund pr = new frmRefund();
         pr.MdiParent = this;
         pr.StartPosition = FormStartPosition.CenterScreen;
         pr.Show();
     }

 }
 private void purchaseFormToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmPurchase)))
     {
         frmPurchase p = new frmPurchase();
         p.MdiParent = this;
         p.StartPosition = FormStartPosition.CenterScreen;
         p.Show();
     }

 }
 private void paymentVoucherToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmPayment)))
     {
         frmPayment p = new frmPayment();
         p.MdiParent = this;
         p.StartPosition = FormStartPosition.CenterScreen;
         p.Show();
     }

 }
 private void performaInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
 {
     //if (!CreateSingleInstance(typeof(frmPerformaInv)))
     //{
     //    frmPerformaInv p1 = new frmPerformaInv();
     //    p1.MdiParent = this;
     //    p1.StartPosition = FormStartPosition.CenterScreen;
     //    p1.Show();
     //}

 }

 private void itemMasterColorSizeToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmItemColor)))
     {
         frmItemColor p1 = new frmItemColor();
         p1.MdiParent = this;
         p1.StartPosition = FormStartPosition.CenterScreen;
         p1.Show();
     }
 }
 private void deliveryNoteToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmItemColor)))
     {
         frmDeliveryNote p1 = new frmDeliveryNote();
         p1.MdiParent = this;
         p1.StartPosition = FormStartPosition.CenterScreen;
         p1.Show();
     }
 }

 private void billOfSupplyToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmbillofsupp)))
     {
         frmbillofsupp p1 = new frmbillofsupp();
         p1.MdiParent = this;
         p1.StartPosition = FormStartPosition.CenterScreen;
         p1.Show();
     }
 }

 private void debitNoteToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmDebitNote)))
     {
         frmDebitNote p1 = new frmDebitNote();
         p1.MdiParent = this;
         p1.StartPosition = FormStartPosition.CenterScreen;
         p1.Show();
     }
 }

 private void creditNoteToolStripMenuItem_Click(object sender, EventArgs e)
 {
     //if (!CreateSingleInstance(typeof(frmCreditNote)))
     //{
     //    frmCreditNote p1 = new frmCreditNote();
     //    p1.MdiParent = this;
     //    p1.StartPosition = FormStartPosition.CenterScreen;
     //    p1.Show();
     //}

 }

        private void purchaseEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!CreateSingleInstance(typeof(frmPurchase)))
            {
                frmPurchase p1 = new frmPurchase();
                p1.MdiParent = this;
                p1.StartPosition = FormStartPosition.CenterScreen;
                p1.Show();
            }
        }

        private void partyLedgerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!CreateSingleInstance(typeof(frmSLedger)))
            {
                GlobalCls.customer_supp = "c";
                frmSLedger p1 = new frmSLedger();
                p1.MdiParent = this;
                p1.StartPosition = FormStartPosition.CenterScreen;
                p1.Show();
            }
        }

        private void supplierLedgerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!CreateSingleInstance(typeof(frmSLedger)))
            {
                GlobalCls.customer_supp = "s";
                frmSLedger p1 = new frmSLedger();
                p1.MdiParent = this;
                p1.StartPosition = FormStartPosition.CenterScreen;
                p1.Show();
            }
        }
    }
}
