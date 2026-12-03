using UnityEngine;

public class ShipTransparencyController
    : MonoBehaviour,
        IGamePlayEventListener<InputFirstPerson>
{
    [SerializeField, Range(0, 1)]
    private float fpAlpha;

    [SerializeField]
    Material transparent;

    [SerializeField]
    Material opaque;
    MeshRenderer renderer;

    void Start()
    {
        GameplayEventBus.Register<InputFirstPerson>(this);
        opaque = GlobalValues.Instance.ShipHullOpaque;
        transparent = GlobalValues.Instance.ShipHullTransp;
    }

    void Update()
    {
        if (renderer == null)
        {
            renderer = GetComponent<MeshRenderer>();
        }

        // renderer.
    }

    public void OnGameplayEvent(InputFirstPerson gameplayEvent)
    {
        if (renderer == null)
            return;
        renderer.sharedMaterial = gameplayEvent.active ? transparent : opaque;
    }

    void OnDestroy()
    {
        GameplayEventBus.UnregisterAllOf(this);
    }
}
