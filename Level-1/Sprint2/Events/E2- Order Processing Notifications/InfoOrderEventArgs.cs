
public class InfoOrderEventArgs : EventArgs
{
    public InfoOrderEventArgs(OrderStatus newStatus, OrderStatus previousStatus)
    {
        NewStatus = newStatus;
        PreviousStatus = previousStatus;
    }

    public OrderStatus NewStatus { get; }

    public OrderStatus PreviousStatus { get; }
}
