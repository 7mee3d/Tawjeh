
public class Order
{
    public Order(int orderId, string customerName)
    {
        OrderId = orderId;
        CustomerName = customerName;
        Status = OrderStatus.Pending;
    }

    public event EventHandler<InfoOrderEventArgs> OnStatusChanged;

    public int OrderId { get; private set; }

    public string CustomerName { get; private set; } = string.Empty;

    public OrderStatus Status { get; private set; }

    public void ChangeStatus(OrderStatus newStatus)
    {
        if (!Enum.IsDefined(newStatus))
        {
            System.Console.WriteLine("This status is not defined.");
            return;
        }

        if (newStatus == Status)
        {
            System.Console.WriteLine("The order already has this status.");
            return;
        }

        var previousStatus = Status;

        Status = newStatus;

        OnStatusChanged?.Invoke(
            this,
            new InfoOrderEventArgs(Status, previousStatus)
        );
    }
}
