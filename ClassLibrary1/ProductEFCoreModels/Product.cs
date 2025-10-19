using System;
using System.Collections.Generic;

namespace ClassLibrary1.ProductEFCoreModels;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public bool DeleteFlag { get; set; }

    public DateTime CreateDateTime { get; set; }

    public DateTime ModifiedDateTiem { get; set; }
}
