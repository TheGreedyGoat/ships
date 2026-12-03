using Fleets;
using UnityEngine;

public class EventJoinFleet : IGameplayEvent
{
    public IHittableObject joining;
    public Fleet fleet;

    public EventJoinFleet(IHittableObject joining, Fleet fleet)
    {
        this.joining = joining;
        this.fleet = fleet;
    }
}
