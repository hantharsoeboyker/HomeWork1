using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ProdutDapper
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
            using (IDbConnection db = new SqlConnection(sqlConnection.ConnectionString))
            {
                db.Open();
                string query = @"SELECT [ProductId]
      ,[ProductName]
      ,[Quantity]
      ,[Price]
      ,[DeleteFlag]
      ,[CreateDateTime]
      ,[ModifiedDateTiem]
  FROM [dbo].[Product]";
                List<ProductList> lst = db.Query<ProductList>(query).ToList();
                for (int i = 0; i < lst.Count; i++)
                {
                    Console.WriteLine(lst[i].ProductId);
                    Console.WriteLine(lst[i].ProductName);
                }
            }
        }
        public void create()
        {
            using (IDbConnection db = new SqlConnection(sqlConnection.ConnectionString))
            {
                db.Open();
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
                int message = db.Execute(query);

                Console.WriteLine(message > 0 ? "Creating Success." : "Creating Failed.");
            }
        }
        public void update()
        {
            using (IDbConnection db = new SqlConnection(sqlConnection.ConnectionString))
            {
                db.Open();
                string query = @"
      UPDATE [dbo].[Product]
   SET [ProductName] = 'Shan noodle'
      ,[Quantity] = 5
      ,[Price] = 3000
      ,[DeleteFlag] = 0
      ,[CreateDateTime] = DateTime.Now
      ,[ModifiedDateTiem] = DateTime.Now
 WHERE Productid=7";
                int message = db.Execute(query);
                Console.WriteLine(message > 0 ? "Updating Success." : "Updating Failed.");
            }
        }
        public void delete()
        {
            using (IDbConnection db = new SqlConnection(sqlConnection.ConnectionString))
            {
                db.Open();
                string query = @"DELETE FROM [dbo].[Product]
      WHERE Productid=11";
                int message = db.Execute(query);
                Console.WriteLine(message > 0 ? "Deleting Success." : "Deleting Failed.");
            }
        }

    }
    public class ProductList
    {
        public int Productid { get; set; }
        public bool ProductId { get; internal set; }
        public required string ProductName{ get; set;}
        public int Quanlity { get; set; }
        public bool DeleteFalg { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime ModifiedDateTime { get; set; }
    }
}

