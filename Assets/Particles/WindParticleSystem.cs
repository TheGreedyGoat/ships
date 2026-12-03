using UnityEngine;

public class WindParticleSystem : MonoBehaviour
{
    // Transform player;

    ParticleSystem system;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        system = GetComponent<ParticleSystem>();
    }

    static readonly AnimationCurve UnitCurve = AnimationCurve.Constant(
        0f,
        1f,
        1f
    );

    // Update is called once per frame
    void Update()
    {
        var wind = WeatherManager.Instance.currentWind;

        var emission = system.emission;
        emission.rateOverTimeMultiplier = wind.magnitude;

        var velocity = system.velocityOverLifetime;

        velocity.space = ParticleSystemSimulationSpace.World;

        velocity.x = new ParticleSystem.MinMaxCurve(wind.x, UnitCurve);
        velocity.z = new ParticleSystem.MinMaxCurve(wind.z, UnitCurve);
    }
}
