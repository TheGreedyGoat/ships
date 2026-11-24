using System;
using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]
public class NPCGUI
{
    // private VisualElement healthContainer;
    // private VisualElement healthBar;

    [SerializeField]
    private HealthBarController hbController;

    [SerializeField, Range(100, 1000)]
    float HealthBarWidth;

    [SerializeField, Range(50, 100)]
    float HealthBarHeight;

    [SerializeField, Range(0, 50)]
    float healthContainerElevation;

    private PanelRenderer ui;
    public HitPoints hp;

    public void Setup(PanelRenderer ui, HitPoints hp)
    {
        ui.RegisterUIReloadCallback(OnUIReload);
        this.ui = ui;
        this.hp = hp;
    }

    void OnUIReload(
        PanelRenderer renderer,
        VisualElement rootElement,
        int version
    )
    {
        hbController.CreateFromRoot(rootElement, hp);
        hbController.Positioning = Position.Absolute;
    }

    public void UpdateUI()
    {
        hbController.Width = HealthBarWidth;
        hbController.Height = HealthBarHeight;

        // position
        var screenPoint = Camera.main.WorldToScreenPoint(
            hp.GetPosition() + Vector3.up * healthContainerElevation
        );
        if (screenPoint.z <= 0)
        {
            hbController.Display = DisplayStyle.None;
            return;
        }
        hbController.Display = DisplayStyle.Flex;

        var screenPos = new Vector2(
            screenPoint.x,
            Screen.height - screenPoint.y
        );

        hbController.ScreenPosition = screenPos;
        hbController.UpdateHealthbar();
    }
}
