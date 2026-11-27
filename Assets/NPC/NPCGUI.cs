using System;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]
public class NPCGUI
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
        ui.RegisterUIReloadCallback(OnUIReload);
        this.hp = hp;
        numController.hp = hp;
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
}
