using Unity.Burst;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class CannonBall : MonoBehaviour
{
    float lifeTime = 0;

    [SerializeField]
    ParticleSystem impactBurst;

    void Update()
    {
        lifeTime += Time.deltaTime;

        if (lifeTime >= 10 || transform.position.y < -5)
        {
            ObjectDestroyer.Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger)
            return;
        if (other.TryGetComponent(out IHittableObject damagable))
        {
            damagable.TakeDamage(1);
            if (impactBurst != null)
            {
                Instantiate(
                    impactBurst,
                    transform.position,
                    transform.rotation
                );
            }
        }

        ObjectDestroyer.Destroy(gameObject);
    }
}
