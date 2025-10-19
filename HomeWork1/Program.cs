// See https://aka.ms/new-console-template for more information
using HomeWork1;

Console.WriteLine("Hello, World!");
ProductList pDlst = new ProductList();
pDlst.read();
pDlst.create();
pDlst.update();
pDlst.delete();

ProductSale pDSale = new ProductSale();
pDSale.read();
pDSale.create();

