using System.Collections.Generic;

public class RequestAggroList : RequestEvent<List<AggroData>>
{
    public IHittableObject aggroOwner;
    public IHittableObject aggroTarget;

    public RequestAggroList(
        IHittableObject aggroOwner,
        IHittableObject aggroTarget,
        System.Action<List<AggroData>> reciever
    )
    {
        this.aggroOwner = aggroOwner;
        this.aggroTarget = aggroTarget;
        _reciever = reciever;
    }
}
