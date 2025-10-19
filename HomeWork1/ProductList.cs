using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork1
{
    public class ProductList
    {
        SqlConnectionStringBuilder sqlConnection = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog = "Product",
            UserID = "sa",
            Password = "sasa@123",
            TrustServerCertificate = true
        };
        public void read()
        {
            SqlConnection connect = new SqlConnection(sqlConnection.ConnectionString);
            connect.Open();

            string query = @"SELECT [ProductId]
      ,[ProductName]
      ,[Quantity]
      ,[Price]
      ,[DeleteFlag]
      ,[CreateDateTime]
      ,[ModifiedDateTiem]
  FROM [dbo].[Product]";
            SqlCommand command = new SqlCommand(query, connect);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow dr = dt.Rows[i];
                int rowNo = i + 1;
                Console.WriteLine(rowNo.ToString() + "." + dr["ProductName"] + "(" + dr["Price"]+")");

            }
            connect.Close();

        }
        public void create()
        {


            string query = @"INSERT INTO [dbo].[Product]
           ([ProductName]
           ,[Quantity]
           ,[Price]
           ,[DeleteFlag]
           ,[CreateDateTime]
           ,[ModifiedDateTiem])
     VALUES
           ('Sunday Coffee'
           ,5
           ,450
           ,0
           ,Datetime.Now
           ,Datetime.Now)";
            SqlConnection connect = new SqlConnection(sqlConnection.ConnectionString);
            connect.Open();
            SqlCommand command = new SqlCommand(query, connect);
            int result = command.ExecuteNonQuery();
            connect.Close();
            Console.WriteLine(result > 0 ? "Saving Success." : "Saving Failed.");

        }
        public void update()
        {
            string query = @"UPDATE [dbo].[Product]
   SET [ProductName] = 'Rice'
      ,[Quantity] = 3
      ,[Price] = 1500
      ,[DeleteFlag] = 0
      ,[CreateDateTime] = DateTime.Now
      ,[ModifiedDateTiem] = DateTime.Now
 WHERE ProductId=9";
            SqlConnection connect = new SqlConnection(sqlConnection.ConnectionString);
            connect.Open();
            SqlCommand command = new SqlCommand(query, connect);
            int result = command.ExecuteNonQuery();
            connect.Close();
            Console.WriteLine(result > 0 ? "Updating Success." : "Updating Failed.");
        }
        public void delete()
        {
            string query = @"PDATE [dbo].[Product]
   SET 
      [DeleteFlag] = 1
      ,[CreateDateTime] = DateTime.Now
      ,[ModifiedDateTiem] = DateTime.Now
 WHERE ProductId=5";
            SqlConnection connect = new SqlConnection(sqlConnection.ConnectionString);
            connect.Open();
            SqlCommand command = new SqlCommand(query, connect);
            int result = command.ExecuteNonQuery();
            connect.Close();
            Console.WriteLine(result > 0 ? "Deleting Success." : "Deleting Failed.");
        }
    }
}
