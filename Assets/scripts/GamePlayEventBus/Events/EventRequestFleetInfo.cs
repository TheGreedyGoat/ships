using System;
using Fleets;

public class EventRequestFleetInfo : IGameplayEvent
{
    public IHittableObject member;
    public Action<Fleet> callback;
}
