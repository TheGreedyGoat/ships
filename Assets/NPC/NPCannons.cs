using System;
using UnityEngine;

public class NPCCannons : MonoBehaviour
{
    NPCCore NPC => GetComponentInParent<NPCCore>();
    public ShipCannons Cannons => GetComponent<ShipCannons>();

    public void AimAndFire(Vector3 targetWorldPoint, Vector3 targetVelocity)
    {
        float cannonBallSpeed = Cannons.Stats.CannonBallSpeed;
        Vector3 r = targetWorldPoint - transform.position;
        Vector3 u = targetVelocity;

        Vector3 halfG = Physics.gravity * 0.5f;

        Vector3 v0t = Vector3.zero;

        float t;
        float upperT = 2 * r.magnitude / cannonBallSpeed;
        float lowerT = 0;

        for (int i = 0; i < 10; i++)
        {
            t = (upperT + lowerT) * 0.5f;
            v0t = (r - u * t - halfG * t * t) / t;
            if (v0t.magnitude > cannonBallSpeed)
            // too fast => higher t
            {
                lowerT = t;
            }
            else
            {
                upperT = t;
            }
        }
        Debug.DrawRay(transform.position, v0t);
        Vector2 deltaLeft = Cannons.AimInWorldDirection(0, v0t);
        Vector2 deltaRight = Cannons.AimInWorldDirection(1, v0t);
        if (deltaLeft == Vector2.zero)
        {
            Cannons.Fire(0);
        }
        if (deltaRight == Vector2.zero)
        {
            Cannons.Fire(1);
        }
        // Vector3 localDir = transform.InverseTransformDirection(v0t.normalized);
    }
}
