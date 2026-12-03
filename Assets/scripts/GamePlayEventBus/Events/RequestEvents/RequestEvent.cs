using System;

public abstract class RequestEvent<T> : IGameplayEvent
{
    protected Action<T> _reciever;

    public void Respond(T value)
    {
        _reciever(value);
    }
}
