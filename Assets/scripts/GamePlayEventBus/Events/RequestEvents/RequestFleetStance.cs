using System;
using Fleets;

public enum Stance
{
    Enemy,
    Neutral,
    Friendly,
}

/// <summary>
/// Provides information about the stances of self's fleet towards other's fleet aswell as the fleets themselves
/// </summary>
public class RequestFleetStance : RequestEvent<FleetStanceData>
{
    public IHittableObject self;
    public IHittableObject other;

    /// <summary>
    /// Provides information about the stances of self's fleet towards other's fleet aswell as the fleets themselves
    /// </summary>
    /// <param name="self">
    /// </param>
    /// <param name="other"></param>
    /// <param name="reciever"></param>
    public RequestFleetStance(
        IHittableObject self,
        IHittableObject other,
        Action<FleetStanceData> reciever
    )
    {
        this.self = self;
        this.other = other;
        _reciever = reciever;
    }
}

public class FleetStanceData
{
    public Fleet SelfFleet;
    public Fleet OtherFleet;
    public Stance Stance;

    public FleetStanceData(Fleet selfFleet, Fleet otherFleet, Stance stance)
    {
        SelfFleet = selfFleet;
        OtherFleet = otherFleet;
        Stance = stance;
    }
}
