using System;
using System.Collections.Generic;

namespace MyApp;

public partial class ProductsOrder
{
    public int IdProductsOrders { get; set; }

    public int? IdOrders { get; set; }

    public int? IdProducts { get; set; }

    public virtual Order? IdOrdersNavigation { get; set; }

    public virtual Product? IdProductsNavigation { get; set; }
}
