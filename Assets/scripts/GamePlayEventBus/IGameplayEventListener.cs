public interface IGamePlayEventListener<T>
    where T : IGameplayEvent
{
    public void OnGameplayEvent(T gameplayEvent);
}
