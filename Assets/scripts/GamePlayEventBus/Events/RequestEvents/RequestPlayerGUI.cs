using System;

public class RequestPlayerGUI : RequestEvent<PlayerGUI>
{
    public RequestPlayerGUI(Action<PlayerGUI> reciever)
    {
        _reciever = reciever;
    }
}
