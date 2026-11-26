// source: https://www.youtube.com/watch?v=331VOCEVUOo
public interface IGamePlayEventListener<T>
    where T : IGameplayEvent
{
    public void OnGameplayEvent(T gameplayEvent);
}
