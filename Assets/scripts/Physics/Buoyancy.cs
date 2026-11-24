using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Buoyancy : MonoBehaviour
{
    // [Header("Swimmer Setup")]
    // [SerializeField]
    // float swimmerOffsetX = 0.5f;

    // [SerializeField]
    // float swimmerOffsetY = 0;

    // [SerializeField]
    // float swimmerOffsetZ = 1;

    [Header("Settings")]
    [SerializeField]
    public BuoyancySettings settings;

    [SerializeField]
    public float SinkRate = 1;
    float ForceMultiplier = 1;

    [SerializeField]
    float MinSinkRate = 0.2f;

    [SerializeField]
    float SinkTimeSeconds = 10;

    // [SerializeField]

    Swimmer[] Swimmers
    {
        get => GetComponentsInChildren<Swimmer>();
    }

    float[] sinkWeights;

    Rigidbody body;

    private bool isSinking;

    //
    //  ######  ########    ###    ########  ########
    // ##    ##    ##      ## ##   ##     ##    ##
    // ##          ##     ##   ##  ##     ##    ##
    //  ######     ##    ##     ## ########     ##
    //       ##    ##    ######### ##   ##      ##
    // ##    ##    ##    ##     ## ##    ##     ##
    //  ######     ##    ##     ## ##     ##    ##
    //
    void Start()
    {
        body = GetComponent<Rigidbody>();
    }

    public void Build(
        List<Vector3> localPositions,
        BuoyancySettings settings,
        List<float> weights = null
    )
    {
        this.settings = settings;
        if (weights != null && weights.Count != localPositions.Count)
        {
            throw new System.Exception(
                $"Weights for Buyoancy swimmers need to be null or same length as localPositions.\nlocalPositions Count: {localPositions.Count}\nweights Count : {weights.Count}"
            );
        }
        var swimmerChildren = GetComponentsInChildren<Swimmer>();
        foreach (var s in swimmerChildren)
        {
            if (Application.isPlaying)
                Destroy(s);
            else
                DestroyImmediate(s);
        }
        body = body != null ? body : GetComponent<Rigidbody>();

        for (int i = 0; i < localPositions.Count; i++)
        {
            var swimmer = new GameObject(
                $"Swimmer {i}"
            ).AddComponent<Swimmer>();
            swimmer.transform.parent = transform;
            swimmer.transform.localPosition = localPositions[i];
            swimmer.weight =
                weights == null ? 1f / localPositions.Count : weights[i];
        }
    }

    void FixedUpdate()
    {
        if (isSinking)
            Decay();
        SimBuoyancy();
    }

    void SimBuoyancy()
    {
        foreach (var swimmer in Swimmers)
        {
            float depth = swimmer.GetDepth();
            Vector3 force =
                depth * settings.Force * ForceMultiplier * -Physics.gravity;
            Vector3 pointV = body.GetPointVelocity(swimmer.transform.position);
            force -= Vector3.up * (pointV.y * settings.Damping);

            Vector3 forcePoint =
                body.worldCenterOfMass
                + (swimmer.transform.position - body.worldCenterOfMass)
                    * settings.BuoyancyTorqueFactor;

            body.AddForceAtPosition(
                force * Time.fixedDeltaTime * swimmer.weight,
                forcePoint,
                ForceMode.Acceleration
            );
        }
    }

    public void StartSinking()
    {
        if (isSinking)
            return;
        isSinking = true;
        var choice = Swimmers[Random.Range(0, Swimmers.Length - 1)];
        sinkWeights = new float[Swimmers.Length];
        float maxDist = 0;

        float[] distancesFromChosen = new float[Swimmers.Length];
        for (int i = 0; i < Swimmers.Length; i++)
        {
            float dist = Vector3.Distance(
                Swimmers[i].transform.position,
                choice.transform.position
            );
            distancesFromChosen[i] = dist;
            maxDist = Mathf.Max(maxDist, dist);
        }

        for (int i = 0; i < Swimmers.Length; i++)
        {
            sinkWeights[i] = Mathf.Lerp(
                MinSinkRate,
                1,
                distancesFromChosen[i] / maxDist
            );
        }
    }

    void Decay()
    {
        // buyFactor = Mathf.Max(buyFactor - DecayRate, minBuyFactor);
        for (int i = 0; i < Swimmers.Length; i++)
        {
            var s = Swimmers[i];
            s.transform.localPosition =
                s.transform.localPosition
                + Vector3.up
                    * (SinkRate * Time.fixedDeltaTime * sinkWeights[i]);
        }
        ForceMultiplier *= 0.99f;

        SinkTimeSeconds -= Time.fixedDeltaTime;
        if (SinkTimeSeconds < 0)
        {
            Destroy(this);
        }
    }
}
