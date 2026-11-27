using System;

public class RequestPlayerShip : RequestEvent<PlayerShip>
{
    public RequestPlayerShip(Action<PlayerShip> reciever) =>
        this.reciever = reciever;
}
