using UnityEngine;

public class Cannon : MonoBehaviour
{
    Vector3 directionOfFire = new Vector3(1, 0, 0);
    public IHittableObject Owner;

    public void Fire(
        CannonBall prefab,
        float force,
        float spread,
        CannonStats stats
    )
    {
        Vector3 fireAxis = transform.TransformDirection(
            RandomizeDirection(spread) * directionOfFire
        );
        var ball = Instantiate(
            prefab,
            transform.position + fireAxis * 0.2f,
            Quaternion.identity
        );
        ball.damage = stats.RollDamage(out ball.critical);
        ball.linearVelocity = fireAxis * force;
        ball.shooter = Owner;

        // AddForce(fireAxis * force, ForceMode.Acceleration);
    }

    Quaternion RandomizeDirection(float spread)
    {
        return Quaternion.Euler(
            new(0, Random.Range(-spread, spread), Random.Range(-spread, spread))
        );
    }
}
