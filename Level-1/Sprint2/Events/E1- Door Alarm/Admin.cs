
public class Admin
{
    public void Subscribe(Door door)
    {
        door.OnOpedDoor += Notify;
    }

    public void UnSubscribe(Door door)
    {
        door.OnOpedDoor -= Notify;
        System.Console.WriteLine("Admin unsubscribed successfully.");
    }

    private void Notify(object sender, bool openDoor)
    {
        if (openDoor)
            System.Console.WriteLine("Admin notified: Door has been opened.");
        else
            System.Console.WriteLine("Admin notified: Door has been closed.");
    }
}
