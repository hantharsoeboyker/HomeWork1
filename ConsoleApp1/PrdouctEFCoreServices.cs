using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ProductEFCoreSerices
    {
        public void read()
        {
            ProductListDbContext _db = new ProductListDbContext();
            var stu = _db.Products.ToList();
            for (int i = 0; i < stu.Count; i++)
            {
                Console.WriteLine(stu[i].ProductId);
                Console.WriteLine(stu[i].ProductName);
                Console.WriteLine(stu[i].Quantity);
                Console.WriteLine(stu[i].Price);
                Console.ReadLine();
            }
        }
        public void create()
        {
            ProductListDbContext _db = new ProductListDbContext();
            var item = new Tbl_Product()
            {
                ProductName = "Shan noodle"
      ,
                Quantity = 5
      ,
                Price = 3000
      ,
                DeleteFlag = false
      ,
                CreateDateTime = DateTime.Now
      ,
                ModifiedDateTime = DateTime.Now

            };
            _db.Products.Add(item);
            int i = _db.SaveChanges();
            Console.WriteLine(i > 0 ? 1 : 0);
            Console.ReadLine();
        }
        public void update()
        {
            ProductListDbContext _db = new ProductListDbContext();
            //Linq
            var message = _db.Products.Where(x => x.ProductId > 8).FirstOrDefault();
            //var message = _db.Products.FirstOrDefalult(x => x.ProductId > 10);


            if (message is null)
            {
                return;
            }
            message.DeleteFlag = true;
            int i = _db.SaveChanges();
            Console.WriteLine(i > 0 ? 1 : 0);
            Console.ReadLine();

        }
        public void delete()
        {
            ProductListDbContext _db = new ProductListDbContext();
            var message = _db.Products.Where(x => x.ProductId > 7).FirstOrDefault();
            if (message is null)
            {
                return;
            }
            message.DeleteFlag = true;
            int i = _db.SaveChanges();
            Console.WriteLine(i > 0 ? 1 : 0);
            Console.ReadLine();

        }
    }
}