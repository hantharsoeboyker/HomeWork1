// See https://aka.ms/new-console-template for more information
using ConsoleApp1;

Console.WriteLine("Hello, World!");
ProductEFCoreSerices pEFS = new ProductEFCoreSerices();
pEFS.read();
pEFS.create();
pEFS.update();
pEFS.delete();

SaleEFCore SEF = new SaleEFCore();
SEF.read();
SEF.create();