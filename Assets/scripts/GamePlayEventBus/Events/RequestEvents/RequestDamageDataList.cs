using System.Collections.Generic;
using NPCBehaviour;
using UnityEditorInternal;

public class RequestDamageDataList : RequestEvent<List<DamageTrackerData>>
{
    public IHittableObject victim;
    public IHittableObject attacker;

    public RequestDamageDataList(
        IHittableObject damageReciever,
        IHittableObject attacker,
        System.Action<List<DamageTrackerData>> reciever
    )
    {
        this.victim = damageReciever;
        this.attacker = attacker;
        _reciever = reciever;
    }
}
