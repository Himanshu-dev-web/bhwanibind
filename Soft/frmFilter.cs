using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb ;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using System.IO;
using System.Net.Mail;
using System.Runtime.InteropServices;

namespace Soft
{
 public partial class frmFilter : Form
{

[DllImport("kernel32")]
private static extern long WritePrivateProfileString(string section,
string key, string val, string filePath);
[DllImport("kernel32")]
private static extern int GetPrivateProfileString(string section,
string key, string def, StringBuilder retVal,
int size, string filePath);


OleDbCommand cmd;
string str1;
DataGridViewCheckBoxColumn check;
public delegate void MyDelegate(int arg);
private MyDelegate delInstance;
private MailMessage mail;
private SmtpClient SmtpServer;

public frmFilter()
{
InitializeComponent();
check = new DataGridViewCheckBoxColumn();
check.HeaderText = "Selected";
check.Name = "Selected";
check.Width = 80;
check.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
dgv.Columns.Insert(0, check);
     
#region ini variable
var con = InitializeDb.StartConnection();
cmd = con.CreateCommand();
cmd.CommandText = "select  yarfrom,yarto from setup1";
var rdr = cmd.ExecuteReader();
if (rdr.Read())
{
    this.Date_from.Text = rdr[0].ToString();
    this.to_date.Text  =rdr[1].ToString();
}
rdr.Close(); 
str1 = "currentstatus='" + this.cboStatus.Text + "'";


//cmd.com = "SELECT name FROM firm where Category='app' order by name";
cmd = new OleDbCommand("SELECT name FROM firm where Category='app' order by name", con);
rdr = cmd.ExecuteReader();
while (rdr.Read())
{
    cboApp.Items.Add(rdr.GetString(0));
}
rdr.Close();


#endregion
#region

cmd.CommandText = "SELECT productName FROM Product group by productName";
OleDbDataReader dr = cmd.ExecuteReader();
while (dr.Read())
{
    this.cboProuct.Items.Add(dr.GetString(0));
}
dr.Close();

cmd.CommandText = "SELECT name FROM firm where Category='firm' order by name";
dr = cmd.ExecuteReader();
while (dr.Read())
{
    this.cbofirm.Items.Add(dr.GetString(0));
}
dr.Close();

cmd.CommandText = "SELECT name FROM Customer order by name";
dr = cmd.ExecuteReader();
while (dr.Read())
{
    this.cbocustmer.Items.Add(dr.GetString(0));
}
dr.Close();

cmd.CommandText = "SELECT States FROM city group by States";
dr = cmd.ExecuteReader();
while (dr.Read())
{
    this.cboState.Items.Add(dr.GetString(0));
}
dr.Close();

cmd.CommandText = "SELECT Country FROM city group by Country";
dr = cmd.ExecuteReader();
while (dr.Read())
{
    this.cboCountry.Items.Add(dr.GetString(0));
}
dr.Close();

cmd.CommandText = "SELECT name FROM firm where Category='recby' order by name";
dr = cmd.ExecuteReader();
while (dr.Read())
{
    this.cboRecThrough.Items.Add(dr.GetString(0));
}
dr.Close();
#endregion
bind();
}
private  void bind()
{
#region bind function
    try
    {
        var con = InitializeDb.StartConnection();
       #region cond
        if (this.checksearch.Checked == true)
        {
            if (str1.Length > 0)
            {
                //cmd = new OleDbCommand("Select EnquaryNo,customer_since,Name,Product_cust,Application_custl,Quantity,Unit ,Status_cust,Email from aaa where " + str1, con);
                cmd = new OleDbCommand("Select EnquaryNo,customer_since as Dates,Name as CustomerName,Product_cust as Product,Application_custl as Application,Mobile_cust as ContactNo,Email,Status_cust as CurrentStatus from aaa where " + str1 + " order by Dates", con);
            }
            else
            {
                cmd = new OleDbCommand("Select EnquaryNo,customer_since as Dates,Name as CustomerName,NameProduct_cust as Product,Application_custl as Application,Mobile_cust as ContactNo,Email,Status_cust as CurrentStatus from aaa order by Dates", con);
            }
        }
        else
        {

            if (str1.Length > 0)
            {
                //cmd = new OleDbCommand("Select EnquaryNo,Dates,CustomerName,ProductName,Application,Quantity,Unit ,CurrentStatus,Email from aaa where " + str1, con);
                cmd = new OleDbCommand("Select EnquaryNo,Dates,CustomerName,ProductName,Application,Mobile_Cust as ContactNo,Email ,CurrentStatus from aaa where " + str1 + " order by Dates", con);
            }
            else
            {
                cmd = new OleDbCommand("Select EnquaryNo,Dates,CustomerName,ProductName,Application,Mobile_Cust as ContactNo,Email ,CurrentStatus from aaa order by Dates", con);
            }

        }

        #endregion
        OleDbDataAdapter adp = new OleDbDataAdapter();
        adp.SelectCommand = cmd;
        DataSet ds = new DataSet();
        adp.Fill(ds);
        dgv.DataSource = ds.Tables[0];
    }
    catch (Exception ex)
    { MessageBox.Show(ex.Message); }
#endregion
}
private void cmdView_Click(object sender, EventArgs e)
{
str1 = "";
#region date
//Date===============================================         

string vFDate, vTDate;
vFDate = Convert.ToDateTime(Date_from.Text).ToShortDateString();
vTDate = Convert.ToDateTime(to_date.Text).ToShortDateString();

if (this.checksearch.Checked == true)
{
    str1 = "customer_since Between  Format(#" + vFDate + "#, 'mm/dd/yyyy') And   Format(#" + vTDate + "#, 'mm/dd/yyyy')";
}
else
{
str1 = "dates Between  Format(#" + vFDate + "#, 'mm/dd/yyyy') And   Format(#" + vTDate + "#, 'mm/dd/yyyy')";
}


//customer============================================
#endregion

#region status

if (this.checksearch.Checked == true)
{
    if (this.cboStatus.Text != "")
    {
        str1 += " and  status_cust='" + this.cboStatus.Text + "'";
    }
}
else
{
    if (this.cboStatus.Text != "")
    {
        //str1 = "currentstatus='" + this.cboStatus.Text + "'";
        str1 += " and  currentstatus='" + this.cboStatus.Text + "'";
    }
}

#endregion
#region app
if (this.cboApp.Text != "")
{
    if (str1.Length > 0)
    {
        if (this.checksearch.Checked == true)
        { str1 += " and Application_custl='" + this.cboApp.Text + "'"; }
        else { str1 += " and Application='" + this.cboApp.Text + "'"; }
    }
    else
    {
        if (this.checksearch.Checked == true)
        { str1 = " and Application_custl='" + this.cboApp.Text + "'"; }
        else { str1 = " and Application='" + this.cboApp.Text + "'"; }
    }
}

#endregion
#region customer
if (this.cbocustmer.Text != "")
{
    if (str1.Length > 0)
    {
        if (this.checksearch.Checked == true)
        { str1 += " and name='" + this.cbocustmer.Text + "'"; }
        else { str1 += " and customername='" + this.cbocustmer.Text + "'"; }
    }
    else
    {
        if (this.checksearch.Checked == true)
        { str1 = " and name='" + this.cbocustmer.Text + "'"; }
        else { str1 = " and customername='" + this.cbocustmer.Text + "'"; }
    }
}

#endregion
#region recived by , state , country
//receiveby
if (this.cboRecThrough.Text != "")
{
    if (str1.Length > 0)
    {
        str1 += " and receiveby='" + this.cboRecThrough.Text + "'";
    }
    else
    {
        str1 = "receiveby='" + this.cboRecThrough.Text + "'";
    }
}

//
if (this.cboState.Text != "")
{
    if (str1.Length > 0)
    {
        str1 += " and states='" + this.cboState.Text + "'";
    }
    else
    {
        str1 = "states='" + this.cboState.Text + "'";
    }
}

//
if (this.cboCountry.Text != "")
{
    if (str1.Length > 0)
    {
        str1 += " and Country='" + this.cboCountry.Text + "'";
    }
    else
    {
        str1 = "Country='" + this.cboCountry.Text + "'";
    }
}

#endregion
#region firm,Enquery
if (this.cbofirm.Text != "")
{
    if (str1.Length > 0)
    {
        if (this.checksearch.Checked == true)
        { str1 += " and supply_through_cust='" + this.cbofirm.Text + "'"; }
        else
        {str1 += " and fname='" + this.cbofirm.Text + "'";}
    }
    else
    {
        if (this.checksearch.Checked == true)
        { str1 = " and supply_through_cust='" + this.cbofirm.Text + "'"; }
        else
        { str1 = " and fname='" + this.cbofirm.Text + "'"; }
    }
}


//Enquiry

if (this.cboEnq.Text != "")
{
    if (str1.Length > 0)
    {
        str1 += " and enquiry='" + this.cboEnq.Text + "'";
    }
    else
    {
        str1 = "enquiry='" + this.cboEnq.Text + "'";
    }
}

#endregion
#region Product
if (this.cboProuct.Text != "")
{
    if (str1.Length > 0)
    {
        //str1 += " and productname like '%" + this.cboProuct.Text + "%'";

        if (this.checksearch.Checked == true)
        { str1 += " and product_cust='" + this.cboProuct.Text + "'"; }
        else { str1 += " and productname='" + this.cboProuct.Text + "'"; }


    }
    else
    {
       // str1 = "productname='%" + this.cboProuct.Text + "%'";
        if (this.checksearch.Checked == true)
        { str1 = " and product_cust='" + this.cboProuct.Text + "'"; }
        else { str1 = " and productname='" + this.cboProuct.Text + "'"; }

    }
}
#endregion
#region Quantity

var exp="";

if (this.cboQty.Text != "")
{
    exp = this.cboQty.Text;
}

switch (exp)
{
    case "50-500 KG":
            if (str1.Length > 0)
            {
                str1 += " and (quantity>=" + 50 + " and quantity<=" + 500 + " and unit='KG')";
            }
            else
            {
                str1 = " (quantity>=" + 50 + " and quantity<=" + 500 + " and unit='KG')";
            }
            break;
    case "500-2 TONS":
            if (str1.Length > 0)
            {
                str1 += " and ((quantity>=" + 500 + " and unit='KG') or (quantity<=" + 2 + " and unit='TONS'))";
            }
            else
            {
                str1 = "  ((quantity>=" + 500 + " and unit='KG') or (quantity<=" + 2 + " and unit='TONS'))";
            }
            break;
    case "2.1 - 5 TONS":
            if (str1.Length > 0)
            {
                str1 += " and (quantity>=" + 5.1 + " and quantity<=" + 9 + " and unit='TONS')";
            }
            else
            {
                str1 = "  (quantity>=" + 5.1 + " and quantity<=" + 9 + " and unit='TONS')";
            }
            break;
    case "5.1 - 9 TONS":
            if (str1.Length > 0)
            {
                str1 += " and (quantity>=" + 5.1 + " and quantity<=" + 9 + " and unit='TONS')";
            }
            else
            {
                str1 = "  (quantity>=" + 5.1 + " and quantity<=" + 9 + " and unit='TONS')";
            }
            break;
    case "FULL TRUCK":
            if (str1.Length > 0)
            {
                str1 += " and (quantity>" + 9 + " and unit='TONS')";
            }
            else
            {
                str1 = "  (quantity>" + 9 + " and unit='TONS')";
            }
            break;
        default :
        break;
}

#endregion
bind();
}
private void ToCsV(DataGridView dGV, string filename)
{
try
{
    string stOutput = "";
    string sHeaders = "";
    for (int j = 0; j < dGV.Columns.Count; j++)
    sHeaders = sHeaders.ToString() + Convert.ToString(dGV.Columns[j].HeaderText) + "\t";      
    stOutput += sHeaders + "\r\n";
    for (int i = 0; i < dGV.RowCount - 1; i++)
    {
        string stLine = "";
        for (int j = 0; j < dGV.Rows[i].Cells.Count; j++)
        stLine = stLine.ToString() + Convert.ToString(dGV.Rows[i].Cells[j].Value) + "\t";
        stOutput += stLine + "\r\n";
    }
    Encoding utf16 = Encoding.GetEncoding(1254);
    byte[] output = utf16.GetBytes(stOutput);
    FileStream fs = new FileStream(filename, FileMode.Create,FileAccess.ReadWrite);
    BinaryWriter bw = new BinaryWriter(fs);
    bw.Write(output, 0, output.Length); //write the encoded file
    bw.Flush();
    bw.Close();
    fs.Close();
}
catch (Exception ex)
{MessageBox.Show(ex.Message);};
}  
private void cmdExport_Click(object sender, EventArgs e)
{
    try
    {
        ToCsV(dgv, InitializeDb.szPath + "\\Book1.xls");
        var excelApp = new Microsoft.Office.Interop.Excel.Application();
        excelApp.Visible = true;
            excelApp.Workbooks.Open(InitializeDb.szPath + "\\Book1.xls");
                var fonts = excelApp.get_Range("A1", "I1");
                    fonts.Font.Bold = true;
                        fonts.Font.Size = 13;
                    fonts.Columns.AutoFit();
                Microsoft.Office.Interop.Excel.Borders border = fonts.Borders;
            border.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
        excelApp = null;
    }
    catch (Exception ex)
    { MessageBox.Show(ex.Message); }
}
private void Date_from_Leave(object sender, EventArgs e)
{
    if (ClassLib._IsDate(Date_from.Text) == false)
    {
        MessageBox.Show("Date is Invalid"); 
        Date_from.Focus(); 
    }
}
private void to_date_Leave(object sender, EventArgs e)
{
  if (ClassLib._IsDate(to_date.Text) == false)
    {
        MessageBox.Show("Date is Invalid");
        to_date.Focus();
   }
}
private void cmdExit_Click(object sender, EventArgs e)
{
    this.Close(); 
}
private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
{}
private void cmdOrderList_Click(object sender, EventArgs e)
{
    CR_show cr = new CR_show();
    cr.case_condtion = "req";
    cr.where_condtion = cboMonth.Text.ToString();
    if (cboMonth.Text != "")
    {
        Cursor.Current = Cursors.WaitCursor;
        cr.Show();
        Cursor.Current = Cursors.Default;
    }
}
private void cmdEmailSetting_Click(object sender, EventArgs e)
{
    frmEmail em = new frmEmail();
    em.Show(); 
}
private void button2_Click(object sender, EventArgs e)
{
    delInstance = new MyDelegate(mailFunction);
    try
    {
        delInstance.BeginInvoke(0, null, null);
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.ToString());
    }
}
private void mailFunction(int k)
{
    OleDbCommand cmd;
    string htmlBody = "",subject="",bodyText="";
    mail = new MailMessage();
    var inidata = InitializeDb.IniReadValue("maildata", "smtpserver");
    SmtpServer = new SmtpClient(inidata);
    inidata = InitializeDb.IniReadValue("maildata", "emailid");
    mail.From = new MailAddress(inidata);
    var con = InitializeDb.StartConnection();
    cmd = con.CreateCommand();
    cmd.CommandText = "SELECT * FROM compose";
    var dr = cmd.ExecuteReader();
    if (dr.Read())
    {
       subject = dr[0].ToString();
       bodyText = dr[1].ToString();
    }
  
    int i = 0;
    for (i = 0; i < dgv.Rows.Count; i++)
    {
        if (dgv.Rows[i].Cells[0].Value != null)
        {
            mail.To.Add("" + dgv.Rows[i].Cells["Email"].Value);
            mail.Subject = subject;
            mail.Body = htmlBody;
            mail.IsBodyHtml = true;
            
            //========================================================================
            htmlBody = "<html>";
            htmlBody += "<head>";
            htmlBody += "<meta http-equiv=\"Content-Type\" content=\"text/html; charset=iso-8859-1\" />";
            htmlBody += "<title>Untitled Document</title>";
            htmlBody += "</head>";
            htmlBody += "<body>";
            htmlBody +="<SPAN STYLE=\"color: black; font-size: 13pt\">";
            htmlBody += "<PRE>" + bodyText + "</PRE></SPAN>";
            htmlBody += "</body>";
            htmlBody += "</html>";
            mail.Body = htmlBody;
            SmtpServer.Port = Convert.ToInt16(InitializeDb.IniReadValue("maildata", "port"));

            SmtpServer.UseDefaultCredentials = false;
            SmtpServer.Credentials = new System.Net.NetworkCredential(InitializeDb.IniReadValue("maildata", "username"), InitializeDb.IniReadValue("maildata", "password"));
            SmtpServer.EnableSsl = true;
            try
            {
                SmtpServer.Send(mail);
                mail.To.Clear();
                dgv.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

}

}

}
}

