using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;

namespace Soft
{
    /// <summary>
    /// This class initialized Db and other stuff
    /// </summary>
   internal class InitializeDb
    {
        // this will store the path to file
        private string _dataFilePath;
        //private static bool bCheckedForFolder;

        // connection string
        
        public static string _category;
        public  static string szPath = Application.StartupPath;
        private static string szPathFileName = Assembly.GetExecutingAssembly().Location;
        private static string _connectionString = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=";


        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section,
        string key, string val, string filePath);
        [DllImport("kernel32")]

        private static extern int GetPrivateProfileString(string section,
        string key, string def, StringBuilder retVal,
        int size, string filePath);
        static string D = "";
        static int V = 0;
        public static string SCIST = "";

        public  string appPath
        {
            get { return szPath; }
            private set { szPath = value; }
        }

        protected string DataFilePath
        {
            get { return _dataFilePath; }
            private set { _dataFilePath = value; }
        }

        protected static string ConnectionString
        {
            get { return _connectionString; }
            private set { _connectionString = value; }
        }
        
        public static  string IniReadValue(string Section, string Key)
        {
            StringBuilder temp = new StringBuilder(255);
            string  inipath = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "dataPath.ini");
            int i = GetPrivateProfileString(Section, Key, "", temp, 255, inipath);
            return temp.ToString();
        }

        public static string toword(Double am1)
        {
            
            int AM = 0;
            string  L="";
            AM = Convert.ToInt32(am1);
            AM = (int)(am1);
            SCIST = AM.ToString();
            GlobalCls.amtword_ = AM.ToString();
            L = SCIST.Length.ToString();
            D = "RUPEES ";

            int digt = Convert.ToInt32(SCIST.Length.ToString());
            switch (digt)
            {
                case 1:
                    D = FIRSCIST(Convert.ToInt32(SCIST.Substring(SCIST.Length - 1, 1)));
                    break;
                case 2:
                    GlobalCls.k_ = 1;
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(0, 2));
                    SECOND(GlobalCls.val1);
                    break;
                case 3:
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(0, 1));
                    FIRSCIST(GlobalCls.val1);
                    D = D + "HUNDRED ";
                    GlobalCls.k_ = 2;
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(1, 2));
                    if (GlobalCls.val1 != 0)
                        SECOND(GlobalCls.val1);
                    break;
                case 4:
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(0, 1));
                    D = FIRSCIST(GlobalCls.val1);
                    D = D + "THOUSAND ";
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(1, 1));
                    if (GlobalCls.val1 != 0)
                    {
                        D = FIRSCIST(GlobalCls.val1);
                        D = D + "HUNDRED ";
                    }
                    GlobalCls.k_ = 3;
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(2, 2));
                    if (GlobalCls.val1 > 0)
                        D = SECOND(GlobalCls.val1);
                    break;
                case 5:
                    GlobalCls.k_ = 1;
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(0, 2));
                    D = SECOND(GlobalCls.val1);
                    D = D + "THOUSAND ";
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(2, 1));
                    if (GlobalCls.val1 != 0)
                    {
                        FIRSCIST(GlobalCls.val1);
                        D = D + "HUNDRED ";
                    }
                    GlobalCls.k_ = 4;
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(3, 2));
                    if (GlobalCls.val1 > 0)
                        D = SECOND(GlobalCls.val1);

                    break;
                case 6:
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(0, 1));
                    if (GlobalCls.val1 != 0)
                    {
                        FIRSCIST(GlobalCls.val1);
                        D = D + "LAC ";
                    }
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(1, 2));
                    GlobalCls.k_ = 2;
                    if (GlobalCls.val1 != 0)
                    {
                        SECOND(GlobalCls.val1);
                        D = D + "THOUSAND ";
                    }
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(3, 1));
                    if (GlobalCls.val1 != 0)
                    {
                        FIRSCIST(GlobalCls.val1);
                        D = D + "HUNDRED ";
                    }
                    GlobalCls.k_ = 5;
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(4, 2));
                    SECOND(GlobalCls.val1);
                    break;
                case 7:
                    GlobalCls.k_ = 1;
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(0, 2));
                    SECOND(GlobalCls.val1);
                    D = D + "LAC ";
                    GlobalCls.k_ = 3;
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(2, 2));
                    if (GlobalCls.val1 != 0)
                    {
                        SECOND(GlobalCls.val1);
                        D = D + "THOUSAND ";
                    }

                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(4, 1));
                    if (GlobalCls.val1 != 0)
                    {
                        FIRSCIST(GlobalCls.val1);
                        D = D + "HUNDRED ";
                    }
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(5, 2));
                    GlobalCls.k_ = 6;
                    SECOND(GlobalCls.val1);
                    break;
            }

            if (digt == 8)
            {
                GlobalCls.k_ = 1;
                GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(1, 1));
                FIRSCIST(GlobalCls.val1);
                D = D + "CRORE ";
                GlobalCls.k_ = 3;
                GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(2, 2));
                if (GlobalCls.val1 != 0)
                {
                    SECOND(GlobalCls.val1);
                    D = D + " LAC ";
                }
                GlobalCls.k_ = 5;
                GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(4, 2));
                if (GlobalCls.val1 != 0)
                {
                    SECOND(GlobalCls.val1);
                    D = D + "THOUSAND ";
                }
                GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(6, 1));
                if (GlobalCls.val1 != 0)
                {
                    FIRSCIST(GlobalCls.val1);
                    D = D + "HUNDRED ";
                }
                GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(7, 2));
                GlobalCls.k_ = 8;
                SECOND(V);
            }

            //======================
            int JH = 0;
            JH = (int)am1;
            double  a1 =Math.Round(am1-Convert.ToDouble(JH),2);
            if (a1 > 0)
            {
                var ss = "";

                if (a1.ToString().Length == 3)
                    ss = a1.ToString() + "0";
                else
                    ss = a1.ToString();


                string a2 = Convert.ToString(ss).Substring(2, 2);
                GlobalCls.k_ = 1;

                GlobalCls.val1 = (Convert.ToInt32(a2));
                SCIST = GlobalCls.val1.ToString();
                GlobalCls.amtword_ = GlobalCls.val1.ToString();

                if (GlobalCls.val1 != 0)
                {
                    D = D + "AND PAISE ";
                    SECOND(GlobalCls.val1);
                }

                //======================
            }

            D = D + "ONLY";
            GlobalCls.word_ = D;

            return D;

        }
        private static string FIRSCIST(int v)
        {
            //'***********firSCIST
            int digt = Convert.ToInt32(v);
            switch (digt)
            {
                case 1:
                    D = D + "ONE ";
                    break;
                case 2:
                    D = D + "TWO ";
                    break;
                case 3:
                    D = D + "THREE ";
                    break;
                case 4:
                    D = D + "FOUR ";
                    break;
                case 5:
                    D = D + "FIVE ";
                    break;
                case 6:
                    D = D + "SIX ";
                    break;
                case 7:
                    D = D + "SEVEN ";
                    break;
                case 8:
                    D = D + "EIGHT ";
                    break;
                case 9:
                    D = D + "NINE ";
                    break;
            }

            return D;

        }

        private static string SECOND(int v)
        {

            int digt = Convert.ToInt32(GlobalCls.val1);
            SCIST = GlobalCls.amtword_;  
            //string D = "";
            var kk = 0;
            switch (digt)
            {
                case 10:
                    D = D + "TEN ";
                    kk = 1;
                    break;
                case 11:
                    D = D + "ELEVEN ";
                    kk = 1;
                    break;
                case 12:
                    D = D + "TWELVE ";
                    kk = 1;
                    break;
                case 13:
                    D = D + "THIRTEEN ";
                    kk = 1;
                    break;
                case 14:
                    D = D + "FORTEEN ";
                    kk = 1;
                    break;
                case 15:
                    D = D + "FIFTEEN ";
                    kk = 1;
                    break;
                case 16:
                    D = D + "SIXTEEN ";
                    kk = 1;
                    break;
                case 17:
                    D = D + "SEVENTEEN ";
                    kk = 1;
                    break;
                case 18:
                    D = D + "EIGHTEEN ";
                    kk = 1;
                    break;
                case 19:
                    D = D + "NINTEEN ";
                    kk = 1;
                    break;
                case 20:
                    D = D + "TWENTY ";
                    kk = 1;
                    break;

            }

            if (kk == 0)
            {
                if (digt >= 21 && digt <= 29)
                {
                    D = D + "TWENTY ";
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(GlobalCls.k_, 1));
                    FIRSCIST(GlobalCls.val1);

                }
                else if (digt == 30)
                {
                    D = D + "THIRTY ";
                }
                if (digt >= 1 && digt <= 9)
                {
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(GlobalCls.k_, 1));
                    FIRSCIST(GlobalCls.val1);
                }
                else if (digt >= 31 && digt <= 39)
                {
                    D = D + "THIRTY ";
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(GlobalCls.k_, 1));
                    FIRSCIST(GlobalCls.val1);
                }
                else if (digt == 40)
                {
                    D = D + "FORTY ";
                }
                else if (digt >= 41 && digt <= 49)
                {
                    D = D + "FORTY ";
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(GlobalCls.k_, 1));
                    FIRSCIST(GlobalCls.val1);
                }
                else if (digt == 50)
                {
                    D = D + "FIFTY ";
                }
                else if (digt >= 51 && digt <= 59)
                {
                    D = D + "FIFTY ";
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(GlobalCls.k_, 1));
                    FIRSCIST(GlobalCls.val1);
                }
                else if (digt == 60)
                {
                    D = D + "SIXTY ";
                }
                else if (digt >= 61 && digt <= 69)
                {
                    D = D + "SIXTY ";
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(GlobalCls.k_, 1));
                    FIRSCIST(GlobalCls.val1);
                }
                else if (digt == 70)
                {
                    D = D + "SEVENTY ";
                }
                else if (digt >= 71 && digt <= 79)
                {
                    D = D + "SEVENTY ";
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(GlobalCls.k_, 1));
                    FIRSCIST(GlobalCls.val1);
                }
                else if (digt == 80)
                {
                    D = D + "EIGHTY ";
                }
                else if (digt >= 81 && digt <= 89)
                {
                    D = D + "EIGHTY ";
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(GlobalCls.k_, 1));
                    FIRSCIST(GlobalCls.val1);
                }
                else if (digt == 90)
                {
                    D = D + "NINTY ";
                }
                else if (digt >= 91 && digt <= 99)
                {
                    D = D + "NINTY ";
                    GlobalCls.val1 = Convert.ToInt32(SCIST.Substring(GlobalCls.k_, 1));
                    FIRSCIST(GlobalCls.val1);
                }
            }


            GlobalCls.word_ = D;
            return D;

        }
        public static OleDbConnection StartConnection_info()
        {

            try
            {
                OleDbConnection con = new OleDbConnection();

                var st_ = Assembly.GetExecutingAssembly().Location;
                var path_ = st_.Substring(0, st_.IndexOf("bin") - 1);

                //var ds = szPath + @"\Data\data.mdb";
                var ds = path_ + @"\info.mdb";
                con.ConnectionString = _connectionString + ds;

                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                con.Open();

                return con;
            }
            catch (OleDbException e)
            {
                MessageBox.Show(e.Message);
                return (OleDbConnection)null;
            }

        }
        public  static OleDbConnection StartConnection()
        {
                
                 try
                {
                    OleDbConnection con = new OleDbConnection();
                    
                    var st_ = Assembly.GetExecutingAssembly().Location;
                    var path_ = st_.Substring(0, st_.IndexOf("bin") - 1);

            
                
                   var ds = path_ + @"\" + GlobalCls.session_ + @"\data.mdb";
                   con.ConnectionString = _connectionString + ds + ";Persist Security Info=false;Jet OLEDB:Database Password=vishu.123;";


                  //var ds = path_ + @"\" + GlobalCls.session_ + @"\data.mdb"; 
                  //con.ConnectionString = _connectionString + ds;

                    if (con.State == ConnectionState.Open)
                    {
                    con.Close(); 
                    }
                    con.Open();
                    
                    return con;
                 }
                catch (OleDbException e)
                {
                    MessageBox.Show(e.Message);  
                    return (OleDbConnection)null;
                }
                
        }
    }
}