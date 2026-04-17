using System;
using System.Data;
using System.Data.OleDb;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Windows.Forms;

namespace Soft
{
    class main
    {
        OleDbCommand  com;
        OleDbDataAdapter dataadapter;
        DataSet ds;
        //public Dictionary<string, object> _SqlDataReaderFirstRow;

        public main()
        {

            try
            {
                var con = InitializeDb.StartConnection();  
            }
            catch
            {
                MessageBox.Show("The Server was not found or was not accessible.");
            }


        }
        public int MaxNo(string tablename, string fieldsname)
        {
            com = null;
            com = new OleDbCommand();
            int x1 = 1;
            var con = InitializeDb.StartConnection();

            com = new OleDbCommand("select max(" + fieldsname + ") from " + tablename + "", con);
            OleDbDataReader rdr = com.ExecuteReader();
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
        public string SelectScaler(string tablename, string fieldsname, string criteria)
        {
            
            string sql = "select " + fieldsname + " from " + tablename;
            if (criteria != "")
            {
                sql = sql + " where " + criteria;
            }
            com = null;
            com = new OleDbCommand();
            var con = InitializeDb.StartConnection();  
            com.Connection = con;
            if (com.Connection.State == ConnectionState.Closed)
                com.Connection.Open();
            com.CommandText = sql;
            object res;
            res = com.ExecuteScalar();
            if (res == null)
                res = "";
            return res.ToString();

        }

        public Dictionary<string, object> GetSqlDataReaderFirstRow(
                ref System.Data.SqlClient.SqlConnection _SqlConnection,
                string _SQL)
        {
            // temporary dictionary object array to hold SqlDataReader first row
            Dictionary<string, object> _FirstRow = new Dictionary<string, object>();

            // Set temporary variable to create data reader
            System.Data.SqlClient.SqlDataReader _SqlDataReader = null;

            // lets run the given SQL statement and get the data to SqlDataReader
            try
            {
                // Pass the connection to a command object
                System.Data.SqlClient.SqlCommand _SqlCommand =
                        new System.Data.SqlClient.SqlCommand(_SQL, _SqlConnection);

                // get query results
                _SqlDataReader = _SqlCommand.ExecuteReader();

            }
            catch (Exception _Exception)
            {
                // Error occurred while trying to execute reader
                // send error message to console (change below line to customize error handling)
                Console.WriteLine(_Exception.Message);

                // failed SQL execution, lets return null
                return null;
            }

            // SQL successfully executed, lets return the SqlDataReader First Data Row
            if (_SqlDataReader != null && _SqlDataReader.HasRows && _SqlDataReader.Read())
            {
                // put the first data row in a temporary object array before close SqlDataReader
                //for (int _Column = 0; _Column <= _SqlDataReader.FieldCount - 1; _Column++)
                int _Column = 0;
                while (_SqlDataReader.Read())
                {
                    try
                    {
                        // Add each colum to dictionary
                        _FirstRow.Add(_SqlDataReader.GetName(_Column), _SqlDataReader[_Column]);
                        _Column = _Column + 1;
                    }
                    catch { }
                }
                // close SqlDataReader
                _SqlDataReader.Close();
                _SqlDataReader.Dispose();

                return _FirstRow;
            }
            else
            {
                if (_SqlDataReader != null)
                {
                    // close SqlDataReader
                    _SqlDataReader.Close();
                    _SqlDataReader.Dispose();
                }
                // no data found, return null
                return null;
            }
        }
        public DataSet SelectQry(string tablename, string fieldsname, string criteria, string sort)
        {
            
            
            string sql = "select " + fieldsname + " from " + tablename;
            if (criteria != "")
            {
                sql = sql + " where " + criteria;
            }
            if (sort != "")
            {
                sql = sql + " order by " + sort;
            }

            var con = InitializeDb.StartConnection();  
            dataadapter = new OleDbDataAdapter(sql, con);
            ds = new DataSet("temp");
            dataadapter.Fill(ds, tablename);
            con.Close();
            return ds;


        }

        public DataSet FillCombo(string TableName, string TextField, string ValueField, string Criteria, string Sort)
        {

            ds = new DataSet();
            ds = SelectQry(TableName, TextField + "," + ValueField, Criteria, Sort);
            return ds;

        }
    }
}
