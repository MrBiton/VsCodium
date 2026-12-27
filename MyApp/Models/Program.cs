using MyApp;

Console.WriteLine("1 - список всех товаров \n 2 - список всех пользователей \n3 - список всех заказов \n4 - список всех заказов определенного пользователя \n5 - список товаров в статусах");
int number = int.Parse(Console.ReadLine());

CtotoContext db = new CtotoContext();

switch (number)
{
    case 1:
         foreach(Product product in db.Products)
        {
            Console.WriteLine(product.Name);
        }
    break;
    
    case 2:
        foreach(Product product in db.Products)
        {
            Console.WriteLine(product.Description);
        }
    break;

    case 3:
         foreach(Product product in db.Products)
         {
            Console.WriteLine(product.Price);
         }
    break;

    case 4:
         Console.WriteLine("Введите число");
         int id = int.Parse(Console.ReadLine());
         List<Order> orders = db.Orders.Where(p => p.IdUsers == id).ToList();
         foreach(Order order in orders)
        {
            Console.WriteLine(order.IdOrders);
        }
    break;

    case 5:
         List<Order> created_orders = db.Orders.Where(p => p.Status == "создан").ToList();
         foreach(Order order in created_orders)
        {
            Console.WriteLine(order.IdOrders);
        }
    break;
    
    default:
        Console.WriteLine("Нет такого значения");
        break;
}
