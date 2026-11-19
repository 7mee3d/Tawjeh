
Door door = new();
Admin admin = new();
SecuritySystem security = new();

admin.Subscribe(door);
security.Subscribe(door);

door.OpenDoor();
door.CloseDoor();

admin.UnSubscribe(door);

door.OpenDoor();
door.CloseDoor();
