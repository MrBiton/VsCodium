using System;
using System.Collections.Generic;

namespace MyApp;

public partial class Product
{
    public int IdProducts { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public virtual ICollection<ProductsOrder> ProductsOrders { get; set; } = new List<ProductsOrder>();
}
