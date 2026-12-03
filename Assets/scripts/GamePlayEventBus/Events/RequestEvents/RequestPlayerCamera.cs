using System;

public class RequestPlayerCamera : RequestEvent<PlayerCamera>
{
    public RequestPlayerCamera(Action<PlayerCamera> reciever)
    {
        _reciever = reciever;
    }
}
