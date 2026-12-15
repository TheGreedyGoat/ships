using System;

public interface IRequestable<TSelf>
    : IGamePlayEventListener<SingleInstanceRequest<TSelf>>
{
    TSelf RequestInstance { get; }
    void IGamePlayEventListener<SingleInstanceRequest<TSelf>>.OnGameplayEvent(
        SingleInstanceRequest<TSelf> request
    )
    {
        request.Respond(RequestInstance);
    }
}

public sealed class SingleInstanceRequest<T> : IGameplayEvent
{
    private Action<T> _reciever;

    public SingleInstanceRequest(Action<T> reciever)
    {
        _reciever =
            reciever ?? throw new ArgumentNullException(nameof(reciever));
    }

    public void Respond(T instance)
    {
        _reciever(instance);
    }
}
