public class Door
{
    public event EventHandler<bool> OnOpedDoor;

    private bool _openDoor = false;


    public void OpenDoor()
    {
        if (_openDoor)
        {
            System.Console.WriteLine("The Door Already opned");
            return;
        }

        _openDoor = true;
        OnOpedDoor?.Invoke(this, _openDoor);
        System.Console.WriteLine("The door is opened");
    }

    public void CloseDoor()
    {
        if (!_openDoor)
        {
            System.Console.WriteLine("The door already closed");
            return;
        }
        _openDoor = false;
        OnOpedDoor?.Invoke(this, _openDoor);
        System.Console.WriteLine("The door is closed");

    }
}