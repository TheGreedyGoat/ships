using System;
using Fleets;

public class RequestFleetInfo : RequestEvent<Fleet>
{
    public IHittableObject member;

    public RequestFleetInfo(Action<Fleet> reciever, IHittableObject member)
    {
        this.member = member;
        this.reciever = reciever;
    }
}
