
var order = new Order(1, "Ahmed");

var customer = new Customer();

customer.Subscribe(order);

order.ChangeStatus(OrderStatus.Confirmed);
order.ChangeStatus(OrderStatus.Processing);
order.ChangeStatus(OrderStatus.ReadyForShipping);

customer.UnSubscribe(order);

order.ChangeStatus(OrderStatus.Shipped);
