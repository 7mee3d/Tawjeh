
public class Customer
{
    public void Subscribe(Order order)
    {
        order.OnStatusChanged += Notify;
    }

    public void UnSubscribe(Order order)
    {
        order.OnStatusChanged -= Notify;
    }

    private void Notify(object sender, InfoOrderEventArgs e)
    {
        System.Console.WriteLine($"Order status changed!");
        System.Console.WriteLine($"Previous Status: {e.PreviousStatus}");
        System.Console.WriteLine($"New Status: {e.NewStatus}");
    }
}
