using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using System.Runtime.InteropServices;
using System.Data.OleDb;
using System.Reflection;
namespace Soft
{
    public partial class CR_show : Form
    {
        public String case_condtion { get; set; }
        public String where_condtion { get; set; }
        public String invType { get; set; }
        public String invType_sub { get; set; }
        public String directprint { get; set; }

        public String rptName { get; set; }
        public String value1 { get; set; }


        OleDbCommand cmd;
        public CR_show()
        {
            InitializeComponent();
       }
        private void crView()
        {
            var con = InitializeDb.StartConnection();
            cmd=con.CreateCommand(); 
            var st = Assembly.GetExecutingAssembly().Location;
            var path = st.Substring(0, st.IndexOf("bin") - 1);
            ReportDocument rpt = new ReportDocument();
            DataSet ds;
            OleDbDataAdapter adp;
            var _values = case_condtion;
            var add1 = "";
            var add2 = "";
            var phone = "";
            var pan = "";
            var fadd1 = "";
            var fadd2 = "";
            var city = "";
            var gst = "";
            var cname = "";
            var fyear = "";


            cmd = new OleDbCommand("select cname,add1,add2,city,gst,pan,UNIT_ from setup1", con);
            OleDbDataReader rdr_r = cmd.ExecuteReader();
            if (rdr_r.Read())
            {
                cname = rdr_r["cname"].ToString();
                add1 = rdr_r["add1"].ToString();
                add2 = rdr_r["add2"].ToString();
                city = rdr_r["city"].ToString();
                gst = rdr_r["gst"].ToString();
                pan = rdr_r["pan"].ToString();
                fyear = rdr_r["UNIT_"].ToString();

            }
            rdr_r.Close();


            switch (_values)
            {
                case "pledger":

                    #region ledger

                    DataTable dt = new DataTable();

                    ds = null;
                    frmSLedger f = new frmSLedger();

                    

                    var _st = "select * from GetPLedger " +
                    " WHERE(party= '" + where_condtion + "') order BY RecDate,RecNo";

                    adp = new OleDbDataAdapter(_st, con);


                    ds = new DataSet();
                    adp.Fill(ds, "GetPLedger");


                    rpt.Load(path + "\\rpt\\" + rptName);

                    rpt.SetDataSource(ds);
                    //crystalReportViewer1.ReportSource = rpt;

                    rpt.DataDefinition.FormulaFields["partyname"].Text = "\"" + GlobalCls.Cname + "\"";
                    rpt.DataDefinition.FormulaFields["fyear_"].Text = "\"" + fyear + "\"";
                    crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                    crystalReportViewer1.ReportSource = rpt;


                    break;

                #endregion


                case "salelist":
                    #region saleregister
                    String Qry="";
                    if (invType_sub == "taxregister")
                    {
                        //TaxRegister_Wt
                        Qry = "SELECT * FROM sale  where invoicedate " + where_condtion + " order by InvoiceDate,InvoiceNo";
                        adp = new OleDbDataAdapter(Qry, con);
                        ds = new DataSet();
                        adp.Fill(ds, "sale");
                        adp.Dispose();
                        rpt.Load(path + "\\rpt\\saletaxregiter.rpt");
                        rpt.DataDefinition.FormulaFields["header"].Text = "\"" + "*** Sale Register ***" + "\"";
                    }
                    else if (invType_sub == "ChallanRegister")
                    {   //+ " order by invoiceno"
                        Qry = "SELECT * FROM ChallanRegister where invoicedate " + where_condtion + " order by invoiceno";
                        adp = new OleDbDataAdapter(Qry, con);
                        ds = new DataSet();
                        adp.Fill(ds, "ChallanRegister");
                        adp.Dispose();
                        rpt.Load(path + "\\rpt\\challanRegister.rpt");
                    }
                    else if (invType_sub == "ChallanRegister_New")
                    {   //+ " order by invoiceno"
                        Qry = "SELECT * FROM ChallanRegister where Desgoods='" + value1 + "' and invoicedate " + where_condtion + " order by invoiceDate,InvoiceNo";
                        adp = new OleDbDataAdapter(Qry, con);
                        ds = new DataSet();
                        adp.Fill(ds, "ChallanRegister");
                        adp.Dispose();
                        rpt.Load(path + "\\rpt\\challanRegister_New.rpt");

                    }
                    else if (invType_sub == "SaleRegister_wt")
                    {
                        Qry = "SELECT * FROM SaleRegister_Wt where invoicedate " + where_condtion;
                        adp = new OleDbDataAdapter(Qry, con);
                        ds = new DataSet();
                        adp.Fill(ds, "SaleRegister_Wt");
                        adp.Dispose();
                        rpt.Load(path + "\\rpt\\SaleRegister_wt.rpt");
                    }

                    else if (invType_sub == "PurchaseRegister")
                    {
                        Qry = "SELECT * " +
                            " FROM Purchase where invoicedate " + where_condtion + "order by InvoiceDate,InvoiceNo";
                        adp = new OleDbDataAdapter(Qry, con);
                        ds = new DataSet();
                        adp.Fill(ds, "sale");
                        adp.Dispose();
                        rpt.Load(path + "\\rpt\\saletaxregiter_purchase.rpt");
                        rpt.DataDefinition.FormulaFields["header"].Text = "\"" + "*** Purchase Register ***" + "\"";
                    }

                    else
                    {
                        Qry = "SELECT * FROM sale_s where invoicedate " + where_condtion;
                        adp = new OleDbDataAdapter(Qry, con);
                        ds = new DataSet();
                        adp.Fill(ds, "sale_s");
                        adp.Dispose();
                        rpt.Load(path + "\\rpt\\saleregiter.rpt");

                    }

                    rpt.SetDataSource(ds);
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + cname   + "\"";
                    rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1   + "\"";

                    crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                    crystalReportViewer1.ReportSource = rpt;
                    
                    #endregion

                    break;
                
                case "PerInvoice":

                    #region PerInvoice

                    String Qry_r1 = "SELECT * FROM performa where InvoiceNo=" + where_condtion;
                    adp = new OleDbDataAdapter(Qry_r1, con);
                    ds = new DataSet();
                    adp.Fill(ds, "performa");

                    String Qry11 = "SELECT * FROM performadet where InvoiceNo=" + where_condtion;
                    adp = new OleDbDataAdapter(Qry11, con);
                    adp.Fill(ds, "performadet");

                    adp.Dispose();

                    rpt.Load(path + "\\rpt\\PerInvoice.rpt");
                    rpt.SetDataSource(ds);
                    rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber  + "\"";
                    rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS  + "\"";
                    rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname+ "\"";
                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType  + "\"";

                    rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_   + "\"";


                    if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                    {
                        rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls._cm1 + "\"";
                        rpt.DataDefinition.FormulaFields["cname1"].Text = "\"" + GlobalCls._cm2 + "\"";
                    }
                    else
                    {
                        rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls.Cname  + "\"";
                    }

                    rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1   + "\"";
                    rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                    rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                    rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                    rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                    rpt.DataDefinition.FormulaFields["bank"].Text = "\"" + GlobalCls._bank  + "\"";


                    if (invType_sub != "invAll")
                    {
                        if (directprint == "y")
                        {
                            rpt.PrintToPrinter(1, true, 0, 0);
                            this.Close(); 
                        }
                        else
                        {
                            crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                            crystalReportViewer1.ReportSource = rpt;
                        }

                        
                    }
                    else
                    {
                        
                    var s1_ = "Original for Receipient";
                    var s2_ = "Duplicate for Supplier/Transporter";
                    var s3_ = "Triplicate for Supplier";

    
                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s1_  + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s2_  + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s3_  + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);
                    this.Close(); 

                    }
                    


                
                
                #endregion
                break; 

                case "sinv":
                cmd = new OleDbCommand("select cname,add1,add2,city,gst,pan from setup1", con);
                OleDbDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    cname  = rdr["cname"].ToString();
                    add1 = rdr["add1"].ToString();
                    add2 = rdr["add2"].ToString();
                    city = rdr["city"].ToString();
                    gst = rdr["gst"].ToString();
                    pan = rdr["pan"].ToString();
                }
                    rdr.Close(); 

                #region sale_S

                    String Qry_r = "SELECT * FROM sale where InvoiceNo=" + where_condtion;
                    adp = new OleDbDataAdapter(Qry_r, con);
                    ds = new DataSet();
                    adp.Fill(ds, "sale");

                    String Qry1 = "SELECT * FROM SaleDet where InvoiceNo=" + where_condtion;
                    adp = new OleDbDataAdapter(Qry1, con);
                    adp.Fill(ds, "SaleDet");

                    adp.Dispose();

                    rpt.Load(path + "\\rpt\\invoice.rpt");
                    rpt.SetDataSource(ds);
                    rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber  + "\"";
                    rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS  + "\"";
                    rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + "For " + GlobalCls.Cname+ "\"";
                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType  + "\"";

                    rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_   + "\"";


                    if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                    {
                        rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls._cm1 + "\"";
                        rpt.DataDefinition.FormulaFields["cname1"].Text = "\"" + GlobalCls._cm2 + "\"";
                    }
                    else
                    {
                        rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls.Cname  + "\"";
                    }


                    rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1   + "\"";
                    rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                    rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                    rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                    rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                    rpt.DataDefinition.FormulaFields["bank"].Text = "\"" + GlobalCls._bank  + "\"";


                    if (invType_sub != "invAll")
                    {
                        if (directprint == "y")
                        {
                            rpt.PrintToPrinter(1, true, 0, 0);
                            this.Close(); 
                        }
                        else
                        {
                            crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                            crystalReportViewer1.ReportSource = rpt;
                        }

                        
                    }
                    else
                    {
                        
                    var s1_ = "Original for Receipient";
                    var s2_ = "Duplicate for Supplier/Transporter";
                    var s3_ = "Triplicate for Supplier";

    
                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s1_  + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s2_  + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s3_  + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);
                    this.Close(); 

                    }
                    


                
                
                #endregion
                break;

                case "sinvs":


               cmd = new OleDbCommand("select cname,add1,add2,city,gst,pan from setup1", con);
                OleDbDataReader rdr1 = cmd.ExecuteReader();
                if (rdr1.Read())
                {
                    cname  = rdr1["cname"].ToString();
                    add1 = rdr1["add1"].ToString();
                    add2 = rdr1["add2"].ToString();
                    city = rdr1["city"].ToString();
                    gst = rdr1["gst"].ToString();
                    pan = rdr1["pan"].ToString();
                }
                    rdr1.Close(); 

                #region sale_s

                String Qry_ = "SELECT * FROM sale_S where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry_, con);
                ds = new DataSet();
                adp.Fill(ds, "sale_S");

                String Qry1_ = "SELECT * FROM SaleDet_S where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry1_, con);
                adp.Fill(ds, "SaleDet_S");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\invoiceS.rpt");
                rpt.SetDataSource(ds);
                rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber + "\"";
                rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS + "\"";
                
                rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname + "\"";
                rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType + "\"";

                rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_   + "\"";

                if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls._cm1 + "\"";
                    rpt.DataDefinition.FormulaFields["cname1"].Text = "\"" + GlobalCls._cm2 + "\"";
                }
                else
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls.Cname + "\"";
                }
                
                    rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1   + "\"";
                    rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                    rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                    rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                    rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                    rpt.DataDefinition.FormulaFields["bank"].Text = "\"" + GlobalCls._bank + "\"";

                    if (invType_sub != "invAll")
                    {
                        if (directprint == "y")
                        {
                            rpt.PrintToPrinter(1, true, 0, 0);
                            this.Close();
                        }
                        else
                        {
                            crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                            crystalReportViewer1.ReportSource = rpt;
                        }
                    }
                    else
                    {
                        var s1_ = "Original for Receipient";
                        var s2_ = "Duplicate for Supplier/Transporter";
                        var s3_ = "Triplicate for Supplier";

                    
                        rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s1_ + "\"";
                        rpt.PrintToPrinter(1, true,0, 0);

                        rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s2_ + "\"";
                        rpt.PrintToPrinter(1, true, 0, 0);

                        
                        rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s3_ + "\"";
                        rpt.PrintToPrinter(1, true, 0,0);
                        this.Close();
                    }




                #endregion
                break;
                case "debitnote":

                #region debitnote

                String DN = "SELECT * FROM DebitNote where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(DN, con);
                ds = new DataSet();
                adp.Fill(ds, "DebitNote");

                String DNDET = "SELECT * FROM DebitNoteDet where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(DNDET, con);
                adp.Fill(ds, "DebitNoteDet");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\debitNote.rpt");
                rpt.SetDataSource(ds);
                rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber + "\"";
                rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS + "\"";

                rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname + "\"";
                rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType + "\"";

                rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_ + "\"";

                if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls._cm1 + "\"";
                    rpt.DataDefinition.FormulaFields["cname1"].Text = "\"" + GlobalCls._cm2 + "\"";
                }
                else
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls.Cname + "\"";
                }

                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1 + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                rpt.DataDefinition.FormulaFields["bank"].Text = "\"" + GlobalCls._bank + "\"";

                if (invType_sub != "invAll")
                {
                    if (directprint == "y")
                    {
                        rpt.PrintToPrinter(1, true, 0, 0);
                        this.Close();
                    }
                    else
                    {
                        crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                        crystalReportViewer1.ReportSource = rpt;
                    }
                }
                else
                {
                    var s1_ = "Original for Receipient";
                    var s2_ = "Duplicate for Supplier/Transporter";
                    var s3_ = "Triplicate for Supplier";


                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s1_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s2_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);


                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s3_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);
                    this.Close();
                }




                #endregion
                break;
                case "creditnote":

                #region creditnote

                String cr = "SELECT * FROM CreditNote where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(cr, con);
                ds = new DataSet();
                adp.Fill(ds, "CreditNote");

                String crdet = "SELECT * FROM CreditNoteDet where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(crdet, con);
                adp.Fill(ds, "CreditNoteDet");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\creditNote.rpt");
                rpt.SetDataSource(ds);
                rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber + "\"";
                rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS + "\"";

                rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname + "\"";
                rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType + "\"";

                rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_ + "\"";

                if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls._cm1 + "\"";
                    rpt.DataDefinition.FormulaFields["cname1"].Text = "\"" + GlobalCls._cm2 + "\"";
                }
                else
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls.Cname + "\"";
                }

                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1 + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                rpt.DataDefinition.FormulaFields["bank"].Text = "\"" + GlobalCls._bank + "\"";

                if (invType_sub != "invAll")
                {
                    if (directprint == "y")
                    {
                        rpt.PrintToPrinter(1, true, 0, 0);
                        this.Close();
                    }
                    else
                    {
                        crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                        crystalReportViewer1.ReportSource = rpt;
                    }
                }
                else
                {
                    var s1_ = "Original for Receipient";
                    var s2_ = "Duplicate for Supplier/Transporter";
                    var s3_ = "Triplicate for Supplier";


                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s1_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s2_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);


                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s3_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);
                    this.Close();
                }




                #endregion
                break; 

                case "SaleRCh":
                #region SaleRCh

                String SRCH1 = "SELECT * FROM SaleRCharge where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(SRCH1, con);
                ds = new DataSet();
                adp.Fill(ds, "SaleRCharge");

                String SRCH2 = "SELECT * FROM SaleDetRCharge where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(SRCH2, con);
                adp.Fill(ds, "SaleDetRCharge");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\invoiceRCH.rpt");
                rpt.SetDataSource(ds);
                rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber + "\"";
                rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS + "\"";

                rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname + "\"";
                rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType + "\"";

                rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_ + "\"";

                if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls._cm1 + "\"";
                    rpt.DataDefinition.FormulaFields["cname1"].Text = "\"" + GlobalCls._cm2 + "\"";
                }
                else
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls.Cname + "\"";
                }

                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1 + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                rpt.DataDefinition.FormulaFields["bank"].Text = "\"" + GlobalCls._bank + "\"";

                if (invType_sub != "invAll")
                {
                    if (directprint == "y")
                    {
                        rpt.PrintToPrinter(1, true, 0, 0);
                        this.Close();
                    }
                    else
                    {
                        crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                        crystalReportViewer1.ReportSource = rpt;
                    }
                }
                else
                {
                    var s1_ = "Original for Receipient";
                    var s2_ = "Duplicate for Supplier/Transporter";
                    var s3_ = "Triplicate for Supplier";


                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s1_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s2_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);


                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s3_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);
                    this.Close();
                }




                #endregion
                break;

                case "billofsupp":
                #region billofsupp

                String billsupp = "SELECT * FROM billofsupp where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(billsupp, con);
                ds = new DataSet();
                adp.Fill(ds, "billofsupp");

                String q10 = "SELECT * FROM billofsuppDet where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(q10, con);
                adp.Fill(ds, "billofsuppDet");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\billofsupp.rpt");
                rpt.SetDataSource(ds);
                rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber + "\"";
                rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS + "\"";
                rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname + "\"";
                rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType + "\"";
                rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_ + "\"";
                if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls._cm1 + "\"";
                    rpt.DataDefinition.FormulaFields["cname1"].Text = "\"" + GlobalCls._cm2 + "\"";
                }
                else
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls.Cname + "\"";
                }

                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1 + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                rpt.DataDefinition.FormulaFields["bank"].Text = "\"" + GlobalCls._bank + "\"";

                if (invType_sub != "invAll")
                {
                    if (directprint == "y")
                    {
                        rpt.PrintToPrinter(1, true, 0, 0);
                        this.Close();
                    }
                    else
                    {
                        crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                        crystalReportViewer1.ReportSource = rpt;
                    }
                }
                else
                {
                    var s1_ = "Original for Receipient";
                    var s2_ = "Duplicate for Supplier/Transporter";
                    var s3_ = "Triplicate for Supplier";


                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s1_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s2_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);


                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s3_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);
                    this.Close();
                }




                #endregion
                break;

                case "dnote" :
                #region dnote

                var Qry_order_ = "SELECT * FROM Order_ where InvoiceNo=" + where_condtion + "";
                adp = new OleDbDataAdapter(Qry_order_, con);
                ds = new DataSet();
                adp.Fill(ds, "Order_");

                var Qry_odet = "SELECT * FROM Orderdet where InvoiceNo=" + where_condtion + "";
                adp = new OleDbDataAdapter(Qry_odet, con);
                adp.Fill(ds, "Orderdet");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\challan_tonk.rpt");
                rpt.SetDataSource(ds);
                crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + cname   + "\"";
                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1   + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                
                crystalReportViewer1.ReportSource = rpt;

                #endregion
                break;

                case "packing":
                #region dnote

                var Qry_packing = "SELECT * FROM Order_ where InvoiceNo='" + where_condtion + "'";
                adp = new OleDbDataAdapter(Qry_packing, con);
                ds = new DataSet();
                adp.Fill(ds, "Order_");

                var Qry_packingdet = "SELECT * FROM Orderdet where InvoiceNo='" + where_condtion + "'";
                adp = new OleDbDataAdapter(Qry_packingdet, con);
                adp.Fill(ds, "Orderdet");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\PACKING_tonk.rpt");
                rpt.SetDataSource(ds);
                crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + cname + "\"";
                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1 + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";

                crystalReportViewer1.ReportSource = rpt;

                #endregion
                break;


                case "refundv":
                
                #region refundv

                var Qry_refund = "SELECT * FROM RefundVoucher where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry_refund, con);
                ds = new DataSet();
                adp.Fill(ds, "RefundVoucher");

                var Qry_refundd = "SELECT * FROM RefundVoucherD where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry_refundd, con);
                adp.Fill(ds, "RefundVoucherD");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\refundv.rpt");
                rpt.SetDataSource(ds);
                rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber + "\"";
                rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS + "\"";
                rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname + "\"";
                rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType + "\"";

                rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_   + "\"";
                rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + cname   + "\"";
                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1   + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                crystalReportViewer1.ReportSource = rpt;




                #endregion
                break;

                case "chn":
                cmd = new OleDbCommand("select cname,add1,add2,city,gst,pan from setup1", con);
                OleDbDataReader rdr_ch = cmd.ExecuteReader();
                if (rdr_ch.Read())
                {
                    cname = rdr_ch["cname"].ToString();
                    add1 = rdr_ch["add1"].ToString();
                    add2 = rdr_ch["add2"].ToString();
                    city = rdr_ch["city"].ToString();
                    gst = rdr_ch["gst"].ToString();
                    pan = rdr_ch["pan"].ToString();
                }
                rdr_ch.Close();

                #region sale

                String Qry2 = "SELECT * FROM challan where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry2, con);
                ds = new DataSet();
                adp.Fill(ds, "challan");

                String Qry3 = "SELECT * FROM challanDet where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry3, con);
                adp.Fill(ds, "challanDet");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\challan.rpt");
                rpt.SetDataSource(ds);
                rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber + "\"";
                rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS + "\"";
                rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname + "\"";
                rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType + "\"";

                rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_ + "\"";


                rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + cname + "\"";
                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1 + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";

                crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                crystalReportViewer1.ReportSource = rpt;



                #endregion
                break;


                case "req":

                    Qry = "SELECT * FROM ReOrderList where [MonthName]='" + where_condtion + "'";
                    adp = new OleDbDataAdapter(Qry, con);
                    ds = new DataSet();
                    adp.Fill(ds, "ReOrderList");

                    rpt.Load(path + "\\rpt\\reorderList.rpt");
                    rpt.SetDataSource(ds);
                    crystalReportViewer1.ReportSource = rpt;

                    break;

                case "pdom":
                  

                    Qry = "SELECT * FROM PurchaseDomst where PurNo=" + where_condtion;
                    adp = new OleDbDataAdapter(Qry, con);
                    ds = new DataSet();
                    adp.Fill(ds, "PurchaseDomst");
                    adp = new OleDbDataAdapter("SELECT * FROM product", con);
                    adp.Fill(ds, "product");
                    adp.Dispose();
                    rpt.Load(path + "\\rpt\\purchasedom.rpt");
                    rpt.SetDataSource(ds);
                    rpt.DataDefinition.FormulaFields["fadd1"].Text = "\"" + fadd1 +"\"";
                    rpt.DataDefinition.FormulaFields["fadd2"].Text = "\"" + fadd2 +"\"";

                    rpt.DataDefinition.FormulaFields["phone"].Text = "\"" + phone  +"\"";
                  
                    crystalReportViewer1.ReportSource = rpt;
                    break;
            }
        }
        private void CR_show_Load(object sender, EventArgs e)
        {
            crView();
        }
    }
}
