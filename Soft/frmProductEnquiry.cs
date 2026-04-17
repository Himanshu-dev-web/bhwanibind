using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO; 
using System.Data.OleDb;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Net.Mail;
using System.Linq;
using System.Threading;
using System.Diagnostics;
using System.Text;
using System.Windows.Forms;
namespace Soft
{
 public partial class frmProductEnquiry : Form
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        private MailMessage mail;
        private SmtpClient SmtpServer;
        public bool save_ = false;
      
        public delegate void MyDelegate(int arg);
      #region

        string d = "";
        private string Enqdate = "";
        private string product = "";
        private string psize = "";
        private string fname = "";
        private string faddress = "";
        private string fphone = "";
        private string ffax = "";
        private string fweb = "";
        private string cust_email = "";

        private string desig = "";
  
        private string address = "";
        private string city = "";
        private string states = "";
        private string DearMam = "";
        private string tax1 = "";
        private string taxV1 = "";
        private string tax2 = "";
        private string taxV2 = "";
        private string tax3 = "";
        private string taxV3 = "";
        private string tax4 = "";
        private string taxV4 = "";
        private string extraW = "";
        private string unit_ = "";
        private string frt_ = "";

        private string price_ = "";

        private string CName = "";


      #endregion
        
        private string Quantity;
        private string unit;

        private string Paking;
        private string DeliveryTime;
        private string Transporter;
        private string kindlynote;
        private string name;
        private string director;
        private string paymentterm;
      
        OleDbConnection con;
      
        public frmProductEnquiry()
        {
            InitializeComponent();
            con = InitializeDb.StartConnection();
            inifunction();

            this.cbotax1.Text = this.cbotax1.Items[1].ToString();
            this.cbotax2.Text = this.cbotax1.Items[2].ToString();
            this.cbotax3.Text = this.cbotax1.Items[3].ToString();
            this.cbotax4.Text = this.cbotax1.Items[0].ToString();
            this.cbounit.Text = this.cbounit.Items[0].ToString();

            var i = maxValues();
            txtSNo.Text = i.ToString();
            addFindList();
            this.cboStatus.Text = this.cboStatus.Items[0].ToString();
            this.cboExtra.Text = this.cboExtra.Items[0].ToString();
            if (GlobalCls.EnqCStatus != null)
            {
                if (GlobalCls.EnqCStatus.Length > 0)
                {
                    SearchData();
                }
            }


            if (GlobalCls.EnqNo  != null)
            {
                if (GlobalCls.EnqNo.Length > 0)
                {
                    d = GlobalCls.EnqNo.ToString() ; 
                    SearchData();
                }
            }



            //SetPNameSuggest();
        }

        public void SetPNameSuggest()
        {
            //var con = InitializeDb.StartConnection();
            //cmd = con.CreateCommand();
            //cmd.CommandText = "SELECT Name FROM Customer ORDER BY Name";
            //var rdr = cmd.ExecuteReader();
            //List<string> src = new List<string>();
            //while (rdr.Read())
            //{
            //    src.Add(rdr.GetString(0));
            //}
            //rdr.Close();
            //var autocomp = new AutoCompleteStringCollection();
            //autocomp.AddRange(src.ToArray());
            //txtCName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //txtCName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //txtCName.AutoCompleteCustomSource = autocomp;
        }


        private void inifunction()
        {
            SetSuggest(cmd);

            //con = InitializeDb.StartConnection();
            //cmd = new OleDbCommand();
            //cmd1 = new OleDbCommand();
            //cmd = con.CreateCommand();
            //cmd1 = con.CreateCommand();
            #region fill List

           try
            {
                //-------------------------------------------------------
                
               cmd = new OleDbCommand("SELECT productName FROM Product group by productName",con);
                //cmd.CommandText = "SELECT productName FROM Product group by productName";
                OleDbDataReader dr = cmd.ExecuteReader();
                this.cboProduct.Items.Clear(); 
                while (dr.Read())
                {
                    this.cboProduct.Items.Add(dr.GetString(0));
                }
                dr.Close();

                //cmd.CommandText = "SELECT name FROM firm where Category='firm' order by name";
                cmd = new OleDbCommand("SELECT name FROM firm where Category='firm' order by name", con);
                dr = cmd.ExecuteReader();
                this.cbofirm.Items.Clear();
 
                while (dr.Read())
                {
                    this.cbofirm.Items.Add(dr.GetString(0));
                }
                dr.Close();

                //cmd.CommandText = "SELECT name FROM firm where Category='recby' order by name";
                cmd = new OleDbCommand("SELECT name FROM firm where Category='recby' order by name", con);

                dr = cmd.ExecuteReader();
                this.cboRecThrough.Items.Clear();
 
                while (dr.Read())
                {
                    this.cboRecThrough.Items.Add(dr.GetString(0));
                }
                dr.Close();

                //cmd.CommandText = "SELECT name FROM firm where Category='app' order by name";
                cmd = new OleDbCommand("SELECT name FROM firm where Category='app' order by name", con);
                dr = cmd.ExecuteReader();
                this.cboApp.Items.Clear(); 

                while (dr.Read())
                {
                    this.cboApp.Items.Add(dr.GetString(0));
                }
                dr.Close();

                cmd = new OleDbCommand("SELECT name FROM firm where Category='pay' order by name", con);
                dr = cmd.ExecuteReader();
                this.cboPaymentTerm.Items.Clear();

                while (dr.Read())
                {
                    this.cboPaymentTerm.Items.Add(dr.GetString(0));
                }
                dr.Close();

               
                
                //cmd.CommandText = "SELECT name FROM Transport  order by name";
                cmd = new OleDbCommand("SELECT name FROM Transport  order by name", con);
                dr = cmd.ExecuteReader();
                this.cboTrans.Items.Clear();
 
                while (dr.Read())
                {
                    this.cboTrans.Items.Add(dr.GetString(0));
                }
                dr.Close();

                cmd = new OleDbCommand("SELECT tax FROM taxes order by tax", con);
                //cmd.CommandText = "SELECT tax FROM taxes order by tax";
                dr = cmd.ExecuteReader();
                this.cbotax1.Items.Clear();
                this.cbotax2.Items.Clear();
                this.cbotax3.Items.Clear();
                this.cbotax4.Items.Clear(); 

                while (dr.Read())
                {
                    this.cbotax1.Items.Add(dr.GetString(0));
                    this.cbotax2.Items.Add(dr.GetString(0));
                    this.cbotax3.Items.Add(dr.GetString(0));
                    this.cbotax4.Items.Add(dr.GetString(0));
                }
                dr.Close();

            #endregion
            }
            
            catch (Exception ex)
           { MessageBox.Show(ex.Message); 
           }
  }
        public string createHTMLBody()
        {
      
       #region create HTML
        string htmlBody = "";
        var con = InitializeDb.StartConnection();
        cmd = con.CreateCommand();
        //cmd.CommandText = "SELECT name,address,city,states FROM firm where name='" + fname + "'";
        cmd.CommandText = "select Name,ContactPerson,Mobile,address,city,email,Designation from customer where name='" + txtCName.Text + "'";
        var dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            address = dr[0].ToString();
            CName = dr["address"].ToString() + " ," + dr["city"].ToString();
            city = dr[1].ToString();
            states = dr[2].ToString();
            cust_email = dr["email"].ToString();
            desig = dr["Designation"].ToString(); 

        }

        dr.Close();

        OleDbCommand cmd1;
        cmd1 = new OleDbCommand("SELECT address,city,phone,fax,email FROM firm where name='" + fname + "'", con);
        var dr1 = cmd1.ExecuteReader();
        if (dr1.Read())
        {
            faddress = dr1[0].ToString() + " , " + dr1[1].ToString();
            
            fphone  = dr1[2].ToString();
            ffax  = dr1[3].ToString();
            fweb = dr1[4].ToString();
        }
        dr1.Close(); 
     
       
        htmlBody = "<html>";
        htmlBody += "<head>";
        htmlBody += "<meta http-equiv=\"Content-Type\" content=\"text/html; charset=iso-8859-1\" />";
        htmlBody += "<title>Untitled Document</title>";
        htmlBody += "</head>";
        htmlBody += "<body>";
        //--------------------------------------------------
        htmlBody += "<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\"><h2>OFFER SHEET </h2></td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">Date : " +  DateTime.Today.ToString("dd-MM-yyyy")  +" </td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">To</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">" + address  + " </td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">" + CName  + " </td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">" + city  + " </td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">(" + desig  + ") </td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">" + states   + " </td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">" + cust_email  + " </td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td align=\"left\"><p>&nbsp;</p>";
        htmlBody += "</tr>";
        

        htmlBody += "<tr>";
        htmlBody += "<td  align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td height=\"12\" colspan=\"2\" align=\"left\"></td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">Dear Sir/ Mam, </td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">" + DearMam + "</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";

        var k1 = 0;

        string[] pstr = product.Split(',');

        foreach (object obj in pstr)
        {

            htmlBody += "<tr>";
            htmlBody += "<td colspan=\"2\" align=\"left\" valign=\"top\"><B>Product Name : </B>" + pstr[k1] + "</td>";
            htmlBody += "</tr>";

            htmlBody += "<tr>";
            htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
            htmlBody += "</tr>";

            
            htmlBody += "<tr>";
            htmlBody += "<td  align=\"left\" valign=\"top\"><B>Specification  </B></td>";
            htmlBody += "<td  align=\"left\" valign=\"top\"><B>Value  </B></td>";
            htmlBody += "</tr>";

            htmlBody += "<tr>";
            htmlBody += "<td width=\"271\" align=\"left\">";

            cmd.CommandText = "SELECT  * FROM Product where  ProductName='" + pstr[k1].Trim() + "' and [_Select]='y' order by Aouto";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                  htmlBody += "<tr>";
                  htmlBody += "<td width=\"229\" align=\"left\">";
                  htmlBody += dr["Specification"].ToString() + "</td>";
                  htmlBody += "<td width=\"271\" align=\"left\">" + dr["SpValue"].ToString() + "</td>";
                  htmlBody += "</tr>";
            }
            dr.Close();
            htmlBody += "<tr>";
            htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
            htmlBody += "</tr>";


            k1++;
        }




        htmlBody += "<tr>";
        htmlBody += "<td align=\"left\">&nbsp;</td>";
        htmlBody += "<td align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">Size :<B>" + psize + "</B></td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";

        var _str = "";
        if (tax1.Length > 0)
        {
         //   string a = unit.Substring(0, unit.Length - 1);
            _str = price_ + " -  " + txtPriceAmt.Text + " Per 1 " + unit.Substring(0, unit.Length-1) + " (" + extraW + ")"; 

        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">Price : <b>" + _str  + "</b> </td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">Freight : <b>" + frt_ + "</b> </td>";
        htmlBody += "</tr>";

 
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">Taxes : </td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
 

        if (tax1.Length > 0)
        {
            htmlBody += "<tr>";
            htmlBody += "<td colspan=\"2\" align=\"left\" valign=\"top\">" + tax1 + "   " + taxV1 + " % <br />";
            htmlBody += "</tr>";
        }

        if (tax2.Length > 0)
        {
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\" valign=\"top\">" + tax2 + "   " + taxV2 + " % <br />";
        htmlBody += "</tr>";
        }

        if (tax3.Length > 0)
        {
            htmlBody += "<tr>";
            htmlBody += "<td colspan=\"2\" align=\"left\" valign=\"top\">" + tax3 + "   " + taxV3 + " % <br />";
            htmlBody += "</tr>";
        }

        if (tax4.Length > 0)
        {
            htmlBody += "<tr>";
            htmlBody += "<td colspan=\"2\" align=\"left\" valign=\"top\">" + tax4 + "   " + taxV4 + " % <br />";
            htmlBody += "</tr>";
        }


        }
       else
       {
            
        //----------------------------------------------------------------------    

           //string a = unit.Substring(0, unit.Length - 1);
           _str = price_ + " -  " + txtPriceAmt.Text + " Per 1 " + unit.Substring(0, unit.Length - 1) + " (" + extraW + ")"; 



           //_str = price_ + " -  " + txtPriceAmt.Text + " Per 1 " + unit + " (" + extraW + ")";

           htmlBody += "<tr>";
           htmlBody += "<td colspan=\"2\" align=\"left\">Price : <b>" + _str + "</b> </td>";
           htmlBody += "</tr>";

           htmlBody += "<tr>";
           htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
           htmlBody += "</tr>";

           htmlBody += "<tr>";
           htmlBody += "<td colspan=\"2\" align=\"left\">Freight : <b>" + frt_ + "</b> </td>";
           htmlBody += "</tr>";

           //htmlBody += "<tr>";
           //htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
           //htmlBody += "</tr>";

           //htmlBody += "<tr>";
           //htmlBody += "<td colspan=\"2\" align=\"left\">Taxes : </td>";
           //htmlBody += "</tr>";
           //htmlBody += "<tr>";
           //htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
           //htmlBody += "</tr>";
            
            
            
            
            
            
         //--------------------------------------------------------------------   
            
            _str = "CIF & FOB , CFR    (" + extraW + ")";}
        
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\" valign=\"top\">Quantity : <b>" + Quantity + "   " + unit   + "</b></td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\" valign=\"top\">Packing : <b>" + Paking  + "</b></td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\" valign=\"top\">Delivery Time : <b>" + DeliveryTime  + "</b></td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\" valign=\"top\">Transporter : <b>" + Transporter  + "</b></td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\" valign=\"top\">Payment Term : <b>" + paymentterm + "</b></td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\" valign=\"top\"> Kindly note : <b>" + kindlynote  + "</b></td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\" valign=\"top\">With Best regards </td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td colspan=\"2\" align=\"left\">&nbsp;</td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td  align=\"left\" valign=\"top\"><B>" + name  + " </B></td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td  align=\"left\" valign=\"top\"><B>(" + director + ")</B></td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td  align=\"left\" valign=\"top\"><B>" + fname + "</B></td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td  align=\"left\" valign=\"top\"><B>" + faddress  + "</B></td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td  align=\"left\" valign=\"top\"><B>" + fphone  + "</B></td>";
        htmlBody += "</tr>";
        htmlBody += "<tr>";
        htmlBody += "<td  align=\"left\" valign=\"top\"><B>" + ffax  + "</B></td>";
        htmlBody += "</tr>";

        htmlBody += "<tr>";
        htmlBody += "<td  align=\"left\" valign=\"top\"><B>" + fweb + "</B></td>";
        htmlBody += "</tr>";

        htmlBody += "</table>";
         //---------------------------------------------------
        htmlBody += "</body>";
        htmlBody += "</html>";


#endregion

return htmlBody;

}

  
  private void mailFunction(int k)
     {
       
        #region mail
          
            try
            {
            mail = new MailMessage();
            var inidata = InitializeDb.IniReadValue("maildata", "smtpserver");
            SmtpServer = new SmtpClient(inidata); 
            string htmlBody="";
            inidata = InitializeDb.IniReadValue("maildata", "emailid");
            mail.From = new MailAddress(inidata);
            mail.To.Add(this.lblMail.Text.ToString());
            mail.Subject = "Offer For  : " + this.product;
          #region attechment
            if (txtAttachment1.Text != "")
            {
                var attachment1 = new Attachment("" + txtAttachment1.Text);
                mail.Attachments.Add(attachment1);
            }
            if (txtAttachment2.Text != "")
            {
                var attachment2 = new Attachment("" + txtAttachment2.Text);
                mail.Attachments.Add(attachment2);
            }
            if (txtAttachment3.Text != "")
            {
                var attachment3 = new Attachment("" + txtAttachment3.Text);
                mail.Attachments.Add(attachment3);
            }
            if (txtAttachment4.Text != "")
            {
                var attachment4 = new Attachment("" + txtAttachment4.Text);
                mail.Attachments.Add(attachment4);
            }
            #endregion
            mail.IsBodyHtml = true;
            htmlBody = createHTMLBody();
            mail.Body = htmlBody;
            SmtpServer.Port = Convert.ToInt16(InitializeDb.IniReadValue("maildata", "port"));
            SmtpServer.Credentials = new System.Net.NetworkCredential(InitializeDb.IniReadValue("maildata", "username"), InitializeDb.IniReadValue("maildata", "password"));
            SmtpServer.EnableSsl = true;
           
            SmtpServer.Send(mail);
            MessageBox.Show("Mail successfully send....");
             
            }
            catch (Exception ex)
            {
               MessageBox.Show(ex.Message);
            }
            mail.To.Clear();
            mail.Attachments.Clear();
     #endregion
      //================================================================================
        }
        private void addFindList()
        {
            try
            {
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            #region fill List
                string st = "";

                if (txtCName.TextLength > 0)
                {
                    cmd.CommandText = "SELECT EnquaryNo,EnquaryDate,CustomerName FROM EnquaryDet " +
                    "where Status='" + cboStatus.Text.ToString() + "' and CustomerName='" + txtCName.Text  + "' order by EnquaryNo";
                }
                else
                {
                    cmd.CommandText = "SELECT EnquaryNo,EnquaryDate,CustomerName FROM EnquaryDet " +
                    "where Status='" + cboStatus.Text.ToString() + "' order by EnquaryNo";
                }
                
                OleDbDataReader dr = cmd.ExecuteReader();
                DateTime dt;
                var spaces = "";
                this.listBox1.Items.Clear();  
                while (dr.Read())
                {
                    dt = Convert.ToDateTime(dr[1].ToString());
                    String strDate = "";
                    strDate = dt.ToString("MM/dd/yyyy");
                    if (dr[0].ToString().Length == 1)
                    {
                        spaces = "------   ";
                    }
                    else if (dr[0].ToString().Length == 2)
                    {
                        spaces = "-----  ";
                    }
                    else if (dr[0].ToString().Length == 3)
                    {
                        spaces = "---- ";
                    }
                    else if (dr[0].ToString().Length == 4)
                    {
                        spaces = "---";
                    }
                    st = dr[0].ToString() + spaces + strDate + " ---- " + dr[2].ToString();
                    this.listBox1.Items.Add(st);
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);  
            }
             #endregion
        }
        private void fatchTaxRate(String st, int v)
        {
            #region fatchtaxRate

            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT * FROM taxes where tax='" + st + "'";
            var rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                if (v == 1)
                {
                    txttaxRate1.Text = rdr["value"].ToString();
                }
                else if (v == 2)
                {
                    txttaxRate2.Text = rdr["value"].ToString();
                }
                else if (v == 3)
                {
                    txttaxRate3.Text = rdr["value"].ToString();
                }
                else if (v == 4)
                {
                    txttaxRate4.Text = rdr["value"].ToString();
                }
            }

            rdr.Close();
            #endregion

        }
        public int maxValues()
        {
            
            


            int x1 = 1;
            cmd = new OleDbCommand("select max(EnquaryNo) from EnquaryDet", con);
            //rdr = cmd.ExecuteReader();
            OleDbDataReader rdr = cmd.ExecuteReader();

            if (rdr.Read())
            {
                if (rdr.GetValue(0) != DBNull.Value)
                {
                    x1 = int.Parse(rdr[0].ToString()) + 1;
                }
            }
            return x1;
        }
        private void SetSuggest(OleDbCommand cmd)
        {
            //var con = InitializeDb.StartConnection();
            //cmd = con.CreateCommand();
            # region city
            //cmd.CommandText = "SELECT Name FROM Customer ORDER BY name";
            cmd = new OleDbCommand("SELECT Name FROM Customer ORDER BY name", con);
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
            # endregion
        }
        private void cmdAdd_Click(object sender, EventArgs e)
        {
            frmCustomer ct = new frmCustomer();
            ct.StartPosition = FormStartPosition.CenterScreen;
            ct.ShowDialog(this);
        }
        private void frmProductEnquiry_Load(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void cbotax1_Click(object sender, EventArgs e) { }
        private void cbotax1_SelectedIndexChanged(object sender, EventArgs e)
        {
            fatchTaxRate(cbotax1.Text.ToString(), 1);
        }
        private void cbotax2_SelectedIndexChanged(object sender, EventArgs e)
        {
            fatchTaxRate(cbotax2.Text.ToString(), 2);
        }
        private void cbotax3_SelectedIndexChanged(object sender, EventArgs e)
        {
            fatchTaxRate(cbotax3.Text.ToString(), 3);
        }
        private void SearchData()
        {
            #region search
            try
            {

                var str1 = "";
                //var con = InitializeDb.StartConnection();
                //cmd = con.CreateCommand();
                str1 = listBox1.Text.ToString();
                // Location of the letter ---.
                int i = str1.IndexOf("---");
                // Remainder of string starting at 'c'.

                
                if (i > 0)
                {
                    d = str1.Substring(0, i);

                 
                }
            
                if (GlobalCls.EnqCStatus != null)
                {
                    if (GlobalCls.EnqCStatus.Length > 0)
                        {
                            d = GlobalCls.EnqNo;
                            cboStatus.Text = GlobalCls.EnqCStatus;
                            //cmd.CommandText = "SELECT * FROM EnquaryDet WHERE EnquaryNo = " + GlobalCls.EnqNo + "";
                            cmd = new OleDbCommand("SELECT * FROM EnquaryDet WHERE EnquaryNo = " + GlobalCls.EnqNo + "", con);
                        }   
                        

                }
                else
                {
                    //cmd.CommandText = "SELECT * FROM EnquaryDet WHERE EnquaryNo = " + d + "";
                    cmd = new OleDbCommand("SELECT * FROM EnquaryDet WHERE EnquaryNo = " + d + "", con);
                }
                DateTime dt;


                var dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    dt = Convert.ToDateTime(dr["EnquaryDate"].ToString());
                    Enqdate = dt.ToString("dd/MM/yyyy");
                    dates.Value = dt;
                    txtSNo.Text = dr["EnquaryNo"].ToString();
                    txtCName.Text = dr["CustomerName"].ToString();
                    cboProduct.Text = dr["ProductName"].ToString();
                    product = dr["ProductName"].ToString();
                    cboRecThrough.Text = dr["ReceiveBy"].ToString();
                    cboApp.Text = dr["Application"].ToString();
                    cbofirm.Text = dr["FName"].ToString();
                    fname = dr["FName"].ToString();
                    cboPay.Text = dr["DearMam"].ToString();
                    DearMam = dr["DearMam"].ToString();
                    txtPSize.Text = dr["ProductSize"].ToString();
                    psize = dr["ProductSize"].ToString();
                    cboPrice.Text = dr["Price"].ToString();
                    price_ = dr["Price"].ToString();
                    cbotax1.Text = dr["tax1"].ToString();
                    txttaxRate1.Text = dr["taxvalue1"].ToString();
                    tax1 = dr["tax1"].ToString();
                    taxV1 = dr["taxvalue1"].ToString();
                    cbotax2.Text = dr["tax2"].ToString();
                    txttaxRate2.Text = dr["taxvalue2"].ToString();
                    tax2 = dr["tax2"].ToString();
                    taxV2 = dr["taxvalue2"].ToString();
                    cbotax3.Text = dr["tax3"].ToString();
                    txttaxRate3.Text = dr["taxvalue3"].ToString();
                    tax3 = dr["tax3"].ToString();
                    taxV3 = dr["taxvalue3"].ToString();

                    cbotax4.Text = dr["tax4"].ToString();
                    txttaxRate4.Text = dr["taxvalue4"].ToString();
                    tax4 = dr["tax4"].ToString();
                    taxV4 = dr["taxvalue4"].ToString();

                    txtQty.Text = dr["Quantity"].ToString();
                    Quantity = dr["Quantity"].ToString();
                    txtPacking.Text = dr["Packing"].ToString();
                    Paking = dr["Packing"].ToString();
                    txtDeleiveryTime.Text = dr["DeliveryTime"].ToString();
                    DeliveryTime = dr["DeliveryTime"].ToString();
                    cboTrans.Text = dr["Transporter"].ToString();
                    Transporter = dr["Transporter"].ToString();
                    txtKindlyNote.Text = dr["KindlyNote"].ToString();
                    kindlynote = dr["KindlyNote"].ToString();
                    txtAttachment1.Text = dr["attachment1"].ToString();
                    txtAttachment2.Text = dr["attachment2"].ToString();

                    txtAttachment3.Text = dr["attachment3"].ToString();
                    txtAttachment4.Text = dr["attachment4"].ToString();

                    txtName.Text = dr["Name"].ToString();
                    name = dr["Name"].ToString();
                    txtDirector.Text = dr["Director"].ToString();
                    director = dr["Director"].ToString();
                    cboStatus.Text = dr["Status"].ToString();
                    cbounit.Text = dr["unit"].ToString();
                    unit = dr["unit"].ToString();

                    txtFr.Text = dr["frieght"].ToString();

                    frt_  = dr["frieght"].ToString();


                    cboExtra.Text = dr["ExtraWork"].ToString();
                    extraW = dr["ExtraWork"].ToString();

                    txtEmailFile.Text = dr["EmailFile"].ToString();

                    txtPriceAmt.Text = dr["PriceAmt"].ToString();

                    cboPaymentTerm.Text = dr["PaymentTerm"].ToString();
                    paymentterm = dr["PaymentTerm"].ToString();  



                    if (dr["SampleDisPatched"].ToString() == "yes")
                    {
                        this.radio_yes.Checked = true;
                    }
                    else
                        this.radio_no.Checked = true;
                    
                    this.txtcourier.Text  = dr["CourDet"].ToString();
 

                }
                dr.Close();

                //cmd.CommandText = "SELECT * FROM EnquaryTrans WHERE (EnquaryNo = " + d + " and status='" + cboStatus.Text + "')";
                cmd = new OleDbCommand("SELECT * FROM EnquaryTrans WHERE (EnquaryNo = " + d + " and status='" + cboStatus.Text + "')", con);

                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                   this.StDates.Value = Convert.ToDateTime(dr["Dates"].ToString());
                   //this.txtRem.Text = dr["remarks"].ToString();
                }
                dr.Close();


                
                



           }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);   
            }

            #endregion
         }
        private void cbpPrice_SelectedIndexChanged(object sender, EventArgs e)
        {
            #region enable & disable Control

            if (cboPrice.Text == "RUPEES")
            {
                this.cbotax1.Visible = true;
                this.cbotax2.Visible = true;
                this.cbotax3.Visible = true;
                this.cbotax4.Visible = true;
                this.txttaxRate1.Visible = true;
                this.txttaxRate2.Visible = true;
                this.txttaxRate3.Visible = true;
                this.txttaxRate4.Visible = true;
            }
            else
            {
                this.cbotax1.Visible = false;
                this.cbotax2.Visible = false;
                this.cbotax3.Visible = false;
                this.cbotax4.Visible = false;
                this.cbotax1.Text = "";
                this.cbotax2.Text = "";
                this.cbotax3.Text = "";
                this.cbotax4.Text = "";
                this.txttaxRate1.Visible = false;
                this.txttaxRate2.Visible = false;
                this.txttaxRate3.Visible = false;
                this.txttaxRate4.Visible = false;
                this.txttaxRate1.Text = "";
                this.txttaxRate2.Text = "";
                this.txttaxRate3.Text = "";
                this.txttaxRate4.Text = "";
                
            }
            #endregion
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
     
          #region validate
            if (this.txtCName.Text == "")
            {
                MessageBox.Show("Select The Party Name ....");
                this.txtCName.Focus();
                return;
            }
            if (this.cboProduct.Text == "")
            {
                MessageBox.Show("Select The Product Name ....");
                this.cboProduct.Focus();
                return;
            }

            if (this.cboRecThrough.Text == "")
            {
                MessageBox.Show("Select The Received By ....");
                this.cboRecThrough.Focus();
                return;
            }
            if (this.cboApp.Text == "")
            {
                MessageBox.Show("Select The Application ....");
                cboApp.Focus();
                return;
            }
            if (this.cbofirm.Text == "")
            {
                MessageBox.Show("Select The Firm Name ....");
                cbofirm.Focus();
                return;
            }
            #endregion
          #region save

          //save_ = false;
          var con = InitializeDb.StartConnection();
          cmd = con.CreateCommand();

 try
 {

   var _sampleYes_no="";

   bool isChecked = this.radio_yes.Checked;

   if (isChecked)
       _sampleYes_no = "yes";
   else
       _sampleYes_no = "no";

   if (txtQty.Text.Length == 0) { txtQty.Text = "0"; }
   if (txtPriceAmt.Text.Length == 0) { txtPriceAmt.Text = "0"; }
        
 
    cmd.CommandText = "SELECT COUNT(*) FROM EnquaryDet WHERE EnquaryNo = " + txtSNo.Text.ToString() + "";
    if ((int)cmd.ExecuteScalar() == 0)
    {
        cmd.CommandText = "INSERT INTO EnquaryDet" +
        "(EnquaryNo,EnquaryDate,CustomerName,ProductName,ReceiveBy,Application,FName,DearMam,ProductSize,Price,tax1,taxvalue1," +
        "tax2,taxvalue2,tax3,taxvalue3,Quantity,Packing,DeliveryTime,Transporter,KindlyNote,attachment1,attachment2,Name,Director," +
        "STATUS,dates,tax4,taxvalue4,attachment3,attachment4,unit,Frieght,SampleDisPatched,CourDet,ExtraWork,EmailFile,priceamt,paymentTerm)" +
        " VALUES(" + txtSNo.Text + ",'" + dates.Value + "','" + txtCName.Text + "','" + cboProduct.Text + "','" +
        cboRecThrough.Text + "','" + cboApp.Text + "','" + cbofirm.Text + "','" + cboPay.Text +
        "','" + txtPSize.Text + "','" + cboPrice.Text + "','" + cbotax1.Text + "','" + txttaxRate1.Text +
        "','" + cbotax2.Text + "','" + txttaxRate2.Text + "','" + cbotax3.Text + "','" + txttaxRate3.Text +
        "'," + txtQty.Text + ",'" + txtPacking.Text + "','" + txtDeleiveryTime.Text + "','" + cboTrans.Text +
        "','" + txtKindlyNote.Text + "','" + txtAttachment1.Text + "','" + txtAttachment2.Text + 
        "','" + txtName.Text + "','" + txtDirector.Text + "','" + cboStatus.Text +
        "','" + dates.Text + "','" + cbotax4.Text + "','" + txttaxRate4.Text +
        "','" + txtAttachment3.Text + "','" + txtAttachment4.Text + "','" + cbounit.Text   + "','" + txtFr.Text +
        "','" + _sampleYes_no + "','" + txtcourier.Text + "','" + cboExtra.Text + "','" + txtEmailFile.Text + "'," + txtPriceAmt.Text + ",'" + cboPaymentTerm.Text + "')";
        cmd.ExecuteNonQuery();

        cmd.CommandText = "INSERT INTO EnquaryTrans values(" + txtSNo.Text.ToString() + ",'" + StDates.Value + "','" + cboStatus.Text.ToString() + "','" + "-" + "','" + cbounit.Text.ToString() + "')";
        cmd.ExecuteNonQuery();
        MessageBox.Show("Record Saved ....");
        save_ = true;
    }
else
    {
    cmd.CommandText = "update EnquaryDet set " +
    "EnquaryDate='" + dates.Value + "'," +
    "CustomerName='" + txtCName.Text.ToString() + "'," +
    "ProductName='" + cboProduct.Text.ToString() + "'," +
    "ReceiveBy='" + cboRecThrough.Text.ToString() + "'," +
    "Application='" + cboApp.Text.ToString() + "'," +
    "FName='" + cbofirm.Text.ToString() + "'," +
    "DearMam='" + cboPay.Text.ToString() + "'," +
    "Price='" + cboPrice.Text.ToString() + "'," +
    "tax1='" + cbotax1.Text.ToString() + "'," +
    "taxvalue1='" + txttaxRate1.Text.ToString() + "'," +
    "tax2='" + cbotax2.Text.ToString() + "'," +
    "taxvalue2='" + txttaxRate2.Text.ToString() + "'," +
    "tax3='" + cbotax3.Text.ToString() + "'," +
    "taxvalue3='" + txttaxRate3.Text.ToString() + "'," +
    "tax4='" + cbotax4.Text.ToString() + "'," +
    "taxvalue4='" + txttaxRate4.Text.ToString() + "'," +
    "Quantity=" + txtQty.Text.ToString() + "," +
    "Packing='" + txtPacking.Text.ToString() + "'," +
    "DeliveryTime='" + txtDeleiveryTime.Text.ToString() + "'," +
    "Transporter='" + cboTrans.Text.ToString() + "'," +
    "KindlyNote='" + txtKindlyNote.Text.ToString() + "'," +
    "attachment1='" + txtAttachment1.Text.ToString() + "'," +
    "attachment2='" + txtAttachment2.Text.ToString() + "'," +
    "attachment3='" + txtAttachment3.Text.ToString() + "'," +
    "attachment4='" + txtAttachment4.Text.ToString() + "'," +
    "Name='" + txtName.Text.ToString() + "'," +
    "Director='" + txtDirector.Text.ToString() + "',Status='" + cboStatus.Text.ToString() + "'," +
    "unit='" + cbounit.Text.ToString() + "',frieght='" + txtFr.Text.ToString() + "'," +
    "dates='" + this.StDates.Value + "',SampleDisPatched='" + _sampleYes_no + "',EmailFile='" + txtEmailFile.Text   + "'," +
    "CourDet='" + txtcourier.Text.ToString() + "',ExtraWork='" + cboExtra.Text.ToString() + "',priceamt=" + txtPriceAmt.Text + ",paymentTerm='" + cboPaymentTerm.Text + "'  where EnquaryNo =" + txtSNo.Text.ToString() + "";
     cmd.ExecuteNonQuery();
   
     cmd.CommandText = "SELECT COUNT(*) FROM EnquaryTrans WHERE EnquaryNo = " + txtSNo.Text.ToString() + " and Status='" + cboStatus.Text.ToString()  + "'";
     if ((int)cmd.ExecuteScalar() == 0)
     {
        cmd.CommandText = "INSERT INTO EnquaryTrans values(" + txtSNo.Text.ToString() + ",'" + StDates.Value + "','" + cboStatus.Text.ToString() + "','" + "-" + "','" + cbounit.Text.ToString() + "')";
        cmd.ExecuteNonQuery();
     }
     else
     {
        cmd.CommandText = "update EnquaryTrans set Status='" + cboStatus.Text.ToString() + "',dates='" + StDates.Value + "',remarks='" + "-" + "'  WHERE EnquaryNo = " + txtSNo.Text.ToString() + " and Status='" + cboStatus.Text.ToString() + "'";
        cmd.ExecuteNonQuery();
      }

    ///Update Customer
    ///

    cmd.CommandText = "SELECT * FROM customer WHERE (Name = '" + txtCName.Text + "')";
    var dr = cmd.ExecuteReader();
    if (dr.Read())
    {
        if (dr["Supply_Through"].ToString().Length == 0)
        {
            cmd1.CommandText = "update Customer set Supply_Through='" + cbofirm.Text.ToString() + "'  WHERE Name = '" + txtCName.Text + "'";
            cmd1.ExecuteNonQuery();
        }
        
        if (dr["Application"].ToString().Length == 0)
        {
            cmd1.CommandText = "update Customer set Application='" + cboApp.Text.ToString() + "'  WHERE Name = '" + txtCName.Text + "'";
            cmd1.ExecuteNonQuery();
        }

        if (cboStatus.Text.ToString()  == "MATUCHURED")
        {
            cmd1.CommandText = "update Customer set LastSupplyedDate='" + StDates.Text.ToString() + "'  WHERE Name = '" + txtCName.Text + "'";
            cmd1.ExecuteNonQuery();
        }

    }
        dr.Close(); 
        MessageBox.Show("Record Updated ....");
    }
    }

   catch (Exception ex)
    {
        MessageBox.Show(ex.Message);
    }

#endregion
}
        private void cmdaddfirm_Click(object sender, EventArgs e)
        {
            GlobalCls.isfirm = true; 
            InitializeDb._category = "firm";
            frmFirm fm = new frmFirm();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchData();
        }
        private void cmdRef_Click(object sender, EventArgs e)
        {
            #region blank
           txtSNo.Text = "";
            txtCName.Text = "";
                cboProduct.Text = "";
                    cboRecThrough.Text = "";
                        cboApp.Text = "";
                            cbofirm.Text = "";
                                cboPay.Text = "";
                                    txtPSize.Text = "";
                                        cboPrice.Text = "";
                                            cbotax1.Text = "";
                                                txttaxRate1.Text = "";
                                                    cbotax2.Text = "";
                                                        txttaxRate2.Text = "";
                                                            cbotax3.Text = "";
                                                                txttaxRate3.Text = "";
                                                            txtQty.Text = "";
                                                        txtPacking.Text = "";
                                                    txtDeleiveryTime.Text = "";
                                                cboTrans.Text = "";
                                            txtKindlyNote.Text = "";
                                        txtAttachment1.Text = "";
                                    txtAttachment2.Text = "";
                                txtAttachment3.Text = "";
                            txtAttachment4.Text = "";
                        txttaxRate4.Text = "";
                    cbotax4.Text = "";
                txtFr.Text = "";
            cboProduct.Text = "";
           txtEmailFile.Text = "";
           txtPriceAmt.Text = "";
           cboExtra.Text = "";
           cboPaymentTerm.Text = ""; 

           this.cboStatus.Text = this.cboStatus.Items[0].ToString();
           var i = maxValues();
           txtSNo.Text = i.ToString();

           txtCName.Focus();
           #endregion
            inifunction();
            addFindList();
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            DialogResult dr = ofd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                txtAttachment1.Text = ofd.FileName;
            }
        }
     private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            DialogResult dr = ofd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                txtAttachment2.Text = ofd.FileName;
            }
        }
        private void cndAddTrans_Click(object sender, EventArgs e)
        {
              frmTransPorter fm = new frmTransPorter();
              fm.StartPosition = FormStartPosition.CenterScreen;
              fm.ShowDialog();
        }
        private void cmdAddPro_Click(object sender, EventArgs e)
        {
            frmProduct fm = new frmProduct();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }
     private void cmdMail_Click(object sender, EventArgs e)
        {
            MyDelegate delInstance=new MyDelegate(mailFunction);
            try
            {delInstance.BeginInvoke(0, null, null);}
            catch (Exception ex)
            {
                    MessageBox.Show(ex.ToString());
            }
       }
        private void cbofirm_SelectedIndexChanged(object sender, EventArgs e){}
        private void txtCName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var con = InitializeDb.StartConnection();
                cmd = con.CreateCommand();
                this.lblMail.Text = "";
                cmd.CommandText = "SELECT Email FROM customer WHERE Name= '" + txtCName.Text + "'";
                var dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    this.lblMail.Text = dr["Email"].ToString();
                    //addFindList();
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
           addFindList();
        }
        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            DialogResult dr = ofd.ShowDialog();
            if (dr == DialogResult.OK)
            {
               txtAttachment3.Text = ofd.FileName;
            }
        }
        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            DialogResult dr = ofd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                txtAttachment4.Text = ofd.FileName;
            }
        }
        private void cmdRecBy_Click(object sender, EventArgs e)
        {
            GlobalCls.isfirm = false; 
            InitializeDb._category = "recby";
            frmFirm fm = new frmFirm();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }
        private void cmdApp_Click(object sender, EventArgs e)
        {
            GlobalCls.isfirm = false; 
            InitializeDb._category = "app";
            frmFirm fm = new frmFirm();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }
        private void cbotax4_SelectedIndexChanged(object sender, EventArgs e)
        {
            fatchTaxRate(cbotax4.Text.ToString(), 4);
        }
        private void linkLabel5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            DialogResult dr = ofd.ShowDialog();
            if (dr == DialogResult.OK)
            {
               txtEmailFile.Text = ofd.FileName;
            }
        }
        private void lblView_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           FileInfo fi = new FileInfo("" + txtEmailFile.Text);
           StreamReader sr = fi.OpenText();
           string s = "",st1="";
           while ((s = sr.ReadLine()) != null)
           {
               st1 += s;
           }
           MessageBox.Show(st1); 
        }
        private void frmProductEnquiry_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter) SendKeys.Send("{tab}"); 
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
                        cmd.CommandText = "delete from EnquaryDet WHERE EnquaryNo = " + txtSNo.Text + "";
                            cmd.ExecuteNonQuery();
                                cmd.CommandText = "delete from EnquaryTrans WHERE EnquaryNo = " + txtSNo.Text + "";
                            cmd.ExecuteNonQuery();
                 cmdRef_Click(sender,e );
                }
                catch (Exception ex)
                { MessageBox.Show(ex.Message); }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            GlobalCls.isfirm = false;
            InitializeDb._category = "pay";
            frmFirm fm = new frmFirm();
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
        }
 }
}

   
