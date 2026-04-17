using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.OleDb;
using System.Globalization;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
namespace Soft
{
public class ClassLib
{
    OleDbCommand cmd;

    

    public string enq = "", CStatus = "";
    public  void SetCust_Suggest(TextBox obj)
    {
        var con = InitializeDb.StartConnection();
        cmd = con.CreateCommand();
        # region city
        cmd.CommandText = "SELECT Name FROM Customer ORDER BY name";
        var rdr = cmd.ExecuteReader();
        List<string> src = new List<string>();
        while (rdr.Read())
        {
            src.Add(rdr.GetString(0));
        }
        rdr.Close();
        var autocomp = new AutoCompleteStringCollection();
        autocomp.AddRange(src.ToArray());
        obj.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        obj.AutoCompleteSource = AutoCompleteSource.CustomSource;
        obj.AutoCompleteCustomSource = autocomp;
        # endregion
    }
    public  void  ResetFields(Form cs)
    {
        #region ResetFields

        foreach (Control ctrl in cs.Controls)
        {
            if (ctrl is TextBox)
            {
                TextBox tb = (TextBox)ctrl;
                if (tb != null)
                {
                    tb.Text = string.Empty;
                }
            }
            else if (ctrl is ComboBox)
            {
                ComboBox dd = (ComboBox)ctrl;
                if (dd != null)
                {
                    dd.Text = string.Empty;
                    dd.SelectedIndex = -1;
                }
            }
        }

        #endregion
    } 
    public  void SetFirm_Suggest(TextBox obj)
    {
        var con = InitializeDb.StartConnection();
        cmd = con.CreateCommand();
        # region firm

        cmd.CommandText = "SELECT name FROM firm where Category='firm' order by name";
        var rdr = cmd.ExecuteReader();
        List<string> src = new List<string>();
        while (rdr.Read())
        {
            src.Add(rdr.GetString(0));
        }
        rdr.Close();
        var autocomp = new AutoCompleteStringCollection();
        autocomp.AddRange(src.ToArray());
        obj.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        obj.AutoCompleteSource = AutoCompleteSource.CustomSource;
        obj.AutoCompleteCustomSource = autocomp;
        # endregion
    }
    public static bool _IsDate(Object obj)
{
 #region
   var strDate = obj.ToString();
   try
   {
  
       CultureInfo CultureInfoDateCulture = new CultureInfo("fr-FR");
       DateTime d = DateTime.ParseExact(strDate, "dd/MM/yyyy", CultureInfoDateCulture);
       return true;
   }
catch { return false; }
#endregion
}

}
}

