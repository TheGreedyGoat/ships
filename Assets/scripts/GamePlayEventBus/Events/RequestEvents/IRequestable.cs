using System;

public interface IRequestable<TSelf> : IGamePlayEventListener<Request<TSelf>>
{
    TSelf RequestInstance { get; }
    void IGamePlayEventListener<Request<TSelf>>.OnGameplayEvent(
        Request<TSelf> request
    )
    {
        request.Respond(RequestInstance);
    }
}

public sealed class Request<T> : IGameplayEvent
{
    private Action<T> _reciever;

    public Request(Action<T> reciever)
    {
        _reciever =
            reciever ?? throw new ArgumentNullException(nameof(reciever));
    }

    public void Respond(T instance)
    {
        _reciever(instance);
    }
}
