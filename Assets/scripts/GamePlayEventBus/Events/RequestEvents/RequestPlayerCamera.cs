using System;

public class RequestPlayerCamera : RequestEvent<CameraMovement>
{
    public RequestPlayerCamera(Action<CameraMovement> reciever)
    {
        this.reciever = reciever;
    }
}
