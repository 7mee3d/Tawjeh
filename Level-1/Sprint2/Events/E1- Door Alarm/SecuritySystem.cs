
public class SecuritySystem
{
    public void Subscribe(Door door)
    {
        door.OnOpedDoor += Notify;
    }

    public void UnSubscribe(Door door)
    {
        door.OnOpedDoor -= Notify;
        System.Console.WriteLine("Security System unsubscribed successfully.");
    }

    private void Notify(object sender, bool openDoor)
    {
        if (openDoor)
            System.Console.WriteLine("Security Alert: Unauthorized door opening detected.");
        else
            System.Console.WriteLine("Security System: Door is now secured.");
    }
}
