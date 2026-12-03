using UnityEngine;

public class EventPlayerSpawned : IGameplayEvent
{
    public PlayerShip Player;

    public EventPlayerSpawned(PlayerShip player)
    {
        Debug.Log("Player was spawned");
        Player = player;
    }
}
