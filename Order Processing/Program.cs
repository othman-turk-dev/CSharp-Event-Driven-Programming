public class OrderEventArgs : EventArgs
{
    public int OrderId { get; }
    public double OrderTotalPrice { get; }
    public string ClientEmail { get; }

    public OrderEventArgs(int OrderId, double OrderTotalPrice, string ClientEmail)
    {

        this.OrderId = OrderId;
        this.OrderTotalPrice = OrderTotalPrice;
        this.ClientEmail = ClientEmail;
    }
}
public class Order
{

    public event EventHandler<OrderEventArgs> OnOrderCreatedEvent;
    public void CreateOrder(int OrderId, double OrderTotalPrice, string ClientEmail)
    {

        Console.WriteLine("New order created; now will notify everyone by raising the event!");

        if (OnOrderCreatedEvent != null)
        {

            OnOrderCreatedEvent?.Invoke(this, new OrderEventArgs(OrderId, OrderTotalPrice, ClientEmail));
        }
    }

}
public class EmailService
{

    public void Subscribe(Order order) => order.OnOrderCreatedEvent += HandleOrder;
    public void Unsubscribe(Order order) => order.OnOrderCreatedEvent -= HandleOrder;
    public void HandleOrder(object obj, OrderEventArgs order)
    {

        Console.WriteLine("------- Email Service -------");
        Console.WriteLine($"Order ID: {order.OrderId}");
        Console.WriteLine($"Order Price: {order.OrderTotalPrice}");
        Console.WriteLine($"Email: {order.ClientEmail}");
        Console.WriteLine($"\nSend an email");
        Console.WriteLine("-----------------------------");

        /*
         here you write the code to send the email to the client
         */

        Console.WriteLine();
    }
}
public class SMSSService
{
    public void Subscribe(Order order) => order.OnOrderCreatedEvent += HandleOrder;
    public void Unsubscribe(Order order) => order.OnOrderCreatedEvent -= HandleOrder;
    public void HandleOrder(object obj, OrderEventArgs order)
    {

        Console.WriteLine("------- SMSS Service -------");
        Console.WriteLine($"Order ID: {order.OrderId}");
        Console.WriteLine($"Order Price: {order.OrderTotalPrice}");
        Console.WriteLine($"Email: {order.ClientEmail}");
        Console.WriteLine($"\nSend SMS");
        Console.WriteLine("-----------------------------");

        /*
         here you write the code to send the SMSS to the client
         */

        Console.WriteLine();
    }
}
public class ShippingService
{
    public void Subscribe(Order order) => order.OnOrderCreatedEvent += HandleOrder;
    public void Unsubscribe(Order order) => order.OnOrderCreatedEvent -= HandleOrder;
    public void HandleOrder(object obj, OrderEventArgs order)
    {

        Console.WriteLine("------- Shipping Service -------");
        Console.WriteLine($"Order ID: {order.OrderId}");
        Console.WriteLine($"Order Price: {order.OrderTotalPrice}");
        Console.WriteLine($"Email: {order.ClientEmail}");
        Console.WriteLine($"\nHandle Shipping");
        Console.WriteLine("-----------------------------");

        /*
         here you write the code to handle shipping to the client
         */

        Console.WriteLine();
    }
}


public class Program
{
    static void Main(string[] args)
    {
        
        Order order = new Order();

        SMSSService smsService = new SMSSService();
        EmailService emailService = new EmailService();
        ShippingService shippingService = new ShippingService();

        smsService.Subscribe(order);
        emailService.Subscribe(order);
        shippingService.Subscribe(order);

        order.CreateOrder(1, 350, "Othman@gmail.com");

        smsService.Unsubscribe(order);
        emailService.Unsubscribe(order);

        order.CreateOrder(2, 500, "Koko@gmail.com");
    
    }
}
