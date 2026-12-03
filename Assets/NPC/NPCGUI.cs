using System;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]
public class NPCGUI : IGamePlayEventListener<EventPlayerGUIReload>
{
    [SerializeField]
    private DamageNumberController numController;

    [SerializeField]
    private HealthBarController hbController;

    WorldSpaceGUIElement healthBarWorldSpace;

    [SerializeField, Range(100, 1000)]
    float HealthBarWidth;

    [SerializeField, Range(50, 100)]
    float HealthBarHeight;

    [SerializeField, Range(0, 50)]
    float healthContainerElevation;

    public HitPoints hp;

    public void Setup(PanelRenderer ui, HitPoints hp)
    {
        this.hp = hp;
        numController.hp = hp;
        GameplayEventBus.Register<EventPlayerGUIReload>(this);
        ui.RegisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(
        PanelRenderer renderer,
        VisualElement rootElement,
        int version
    )
    {
        healthBarWorldSpace = new WorldSpaceGUIElement
        {
            child = hbController.CreateHealthbar(hp),
            Positioning = Position.Absolute,
        };
        SetRoot(rootElement);
    }

    void SetRoot(VisualElement rootElement)
    {
        rootElement.Add(healthBarWorldSpace.child);
        numController.root = rootElement;
        numController.Setup();
    }

    public void UpdateUI()
    {
        if (healthBarWorldSpace == null)
            return;
        healthBarWorldSpace.Width = HealthBarWidth;
        healthBarWorldSpace.Height = HealthBarHeight;
        if (!hp.IsDisabled)
            healthBarWorldSpace.WorldPosition =
                hp.GetPosition() + Vector3.up * healthContainerElevation;

        hbController.UpdateHealthbar();
        numController.Update();
    }

    public void OnGameplayEvent(EventPlayerGUIReload gameplayEvent)
    {
        OnUIReload(
            gameplayEvent.renderer,
            gameplayEvent.rootElement,
            gameplayEvent.version
        );
    }
}
