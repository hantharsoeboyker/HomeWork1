// See https://aka.ms/new-console-template for more information
using ConsoleApp1;

Console.WriteLine("Hello, World!");
ProdutDapper pDList = new ProdutDapper();
pDList.read();
pDList.create();
pDList.update();
pDList.delete();


ProductSale PDSale = new ProductSale();
PDSale.read();
PDSale.create();