using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CannonBall : MonoBehaviour
{
    float lifeTime = 0;

    public float damage = 1;
    public bool critical = false;
    bool critTrailSpawned = false;

    [SerializeField]
    Color defaultTrailColor;

    [SerializeField]
    Color critTrailColor;

    Color appliedTrailColor;

    [SerializeField]
    ParticleSystem impactBurst;

    [SerializeField]
    ParticleSystem criticalTrail;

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

    void Start()
    {
        var trail = GetComponent<TrailRenderer>();
        Color color = critical ? critTrailColor : defaultTrailColor;
        trail.startColor = color;
        trail.endColor = color;
        if (critical)
        {
            Instantiate(criticalTrail, transform);
        }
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
            damagable.TakeDamage(
                new DamageInfo(damage, critical, shooter, damagable)
            );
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
