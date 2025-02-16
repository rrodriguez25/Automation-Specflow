using AngusHttpTest.ConfigFiles;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AngusHttpTest.Utilities
{
    public class DBConnections
    {
        ExtentReportLogger _reportlog;
        public DBConnections(ExtentReportLogger reportlog)
        {
            _reportlog = reportlog;
        }

        public DataSet getDBdata(string sql, Boolean usewindowAuth = false, int commandTimout = 60)
        {
            var ConnectionString = "";
            ConnectionString = AppConfig.dbconnectionString;


            using (SqlConnection SQLConnection = new SqlConnection(ConnectionString))
            {
                _reportlog.LogSQLInfo(sql);

                string SQLStatement;
                SQLStatement = sql;
                SqlDataAdapter SQLDataAdapter = new SqlDataAdapter(SQLStatement, SQLConnection);
                SQLDataAdapter.SelectCommand.CommandTimeout = commandTimout;
                DataSet ds = new DataSet();

                // Fill the DataTable with the result of the SQL statement
                SQLDataAdapter.Fill(ds);
                SQLDataAdapter.Dispose();
                return ds;
            }
        }

        public void updateSql(string sql)
        {
            var ConnectionString = "";
            ConnectionString = AppConfig.dbconnectionString;
            //var ConnectionString = getallparams.connectionString;

            using (SqlConnection SQLConnection = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, SQLConnection);
                SQLConnection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void executeSql(string sql, string output = "")
        {
            var ConnectionString = "";
            ConnectionString = AppConfig.dbconnectionString;

            using (SqlConnection SQLConnection = new SqlConnection(ConnectionString))
            {
                SQLConnection.InfoMessage += new SqlInfoMessageEventHandler(myConnection_InfoMessage);
                SqlCommand cmd = new SqlCommand(sql, SQLConnection);
                SQLConnection.Open();
                cmd.ExecuteReader();
            }

            //SQLConnection.InfoMessage += new SqlInfoMessageEventHandler(myConnection_InfoMessage);

            void myConnection_InfoMessage(object sender, SqlInfoMessageEventArgs e)
            {
                output += e.Message + "\n";
                // myStringBuilderDefinedAsClassVariable.AppendLine(e.Message);
            }

            //Console.WriteLine(output);
        }
    }
}
