using System;
using UnityEngine;
using UnityEngine.UIElements;

public abstract class NPCBehaviour : MonoBehaviour
{
    protected enum BehaviourState
    {
        Idle,
        ApproachDistance,
        MatchHeading,
        Disengage,
        PrepareToFire,
    }

    protected Ship Ship => GetComponent<Ship>();

    protected BehaviourState state = BehaviourState.Idle;

    protected NPCCannons CannonController =>
        GetComponentInChildren<NPCCannons>();

    [SerializeField]
    protected Transform target;

    public Transform Target => target;

    protected Vector3 desiredHeading = Vector3.forward;

    public Vector3 DesiredHeading => desiredHeading;

    void Start()
    {
        if (target == null)
            target = Player.Instance.Ship.transform;
    }

    // public abstract Vector3 GetDesiredHeading();

    protected abstract BehaviourState UpdateState();

    void Update()
    {
        state = UpdateState();
    }

    protected Vector3 GetHeadingForClosestBroadSide(Vector3 aimTarget)
    {
        var dirToTarget = (aimTarget - transform.position).normalized;
        var tDotSelf = Vector3.Dot(dirToTarget, transform.right);

        return Quaternion.Euler(0f, 90f * Mathf.Sign(tDotSelf), 0f)
            * (transform.position - aimTarget).normalized;
    }
}
