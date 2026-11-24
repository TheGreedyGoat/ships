using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CannonBall : MonoBehaviour
{
    float lifeTime = 0;

    [SerializeField]
    ParticleSystem impactBurst;

    Rigidbody body;

    public Rigidbody Body
    {
        get
        {
            if (body == null)
            {
                body = GetComponent<Rigidbody>();
            }
            return body;
        }
    }

    public IHittableObject shooter;
    public Vector3 linearVelocity
    {
        get => Body.linearVelocity;
        set => Body.linearVelocity = value;
    }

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
            damagable.TakeDamage(1, shooter);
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
