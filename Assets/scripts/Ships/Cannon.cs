using UnityEngine;

public class Cannon : MonoBehaviour
{
    Vector3 directionOfFire = new Vector3(1, 0, 0);

    public void Fire(Rigidbody prefab, float force, float spread)
    {
        Vector3 fireAxis = transform.TransformDirection(
            RandomizeDirection(spread) * directionOfFire
        );
        var ball = Instantiate(
            prefab,
            transform.position + fireAxis * 0.2f,
            Quaternion.identity
        );
        ball.linearVelocity = fireAxis * force;
        // AddForce(fireAxis * force, ForceMode.Acceleration);
    }

    Quaternion RandomizeDirection(float spread)
    {
        return Quaternion.Euler(
            new(0, Random.Range(-spread, spread), Random.Range(-spread, spread))
        );
    }
}
