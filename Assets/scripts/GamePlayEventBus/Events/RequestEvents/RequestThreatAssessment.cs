using System;
using NPCBehaviour;

public class RequestThreatAssessment : RequestEvent<ThreatAssessment>
{
    public static ThreatAssessment EnsuredResponseRequest(
        IHittableObject entity
    )
    {
        ThreatAssessment response = null;
        new RequestThreatAssessment(
            entity,
            ass =>
            {
                response = ass;
            }
        );

        return response ?? new(entity);
    }

    private IHittableObject tracked;

    public RequestThreatAssessment(
        IHittableObject tracked,
        Action<ThreatAssessment> reciever
    )
    {
        this.tracked = tracked;
        _reciever = reciever;
    }
}
