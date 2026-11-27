using System;

public abstract class RequestEvent<T> : IGameplayEvent
{
    public Action<T> reciever;
}
