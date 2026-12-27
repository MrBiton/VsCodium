using System;
using System.Collections.Generic;

namespace MyApp;

public partial class Order
{
    public int IdOrders { get; set; }

    public DateTime CreateDate { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public string DeliveryAddress { get; set; } = null!;

    public string? TypeOfPayment { get; set; }

    public string? Status { get; set; }

    public int? IdUsers { get; set; }

    public virtual User? IdUsersNavigation { get; set; }

    public virtual ICollection<ProductsOrder> ProductsOrders { get; set; } = new List<ProductsOrder>();
}
