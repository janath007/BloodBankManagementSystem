using System;
using System.Data.SqlClient;

namespace Com.Wipro.BloodBank.Util
{
    public class DBUtil
    {
        public static SqlConnection GetDBConnection()
        {
            SqlConnection con = new SqlConnection(
                "Data Source=orcl;User Id=BB3980612345;Password=BB3980612345;"
            );
            return con;
        }
    }

    public class InsufficientBloodException : Exception
    {
        public override string ToString()
        {
            return "INSUFFICIENT BLOOD STOCK";
        }
    }
}
