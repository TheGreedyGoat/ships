using System;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.UIElements;

[Serializable]
public class HealthBarController
{
    private VisualElement healthContainer;
    private VisualElement healthBar;
    private VisualElement damageBar;
    private Label label;

    [SerializeField, Range(0, 5)]
    float DamageDisplayCooldownSec = 5f;

    private float recentDamage = 0;

    private float currentCooldown;

    [SerializeField]
    VisualTreeAsset healthBarUxml;
    HitPoints hp;

    //
    //  ######   ######## ########       ##  ######  ######## ########
    // ##    ##  ##          ##         ##  ##    ## ##          ##
    // ##        ##          ##        ##   ##       ##          ##
    // ##   #### ######      ##       ##     ######  ######      ##
    // ##    ##  ##          ##      ##           ## ##          ##
    // ##    ##  ##          ##     ##      ##    ## ##          ##
    //  ######   ########    ##    ##        ######  ########    ##
    //

    public StyleEnum<DisplayStyle> Display
    {
        get => healthContainer.style.display;
        set => healthContainer.style.display = value;
    }

    public StyleLength Width
    {
        get => healthContainer.style.width;
        set => healthContainer.style.width = value;
    }
    public StyleLength Height
    {
        get => healthContainer.style.height;
        set => healthContainer.style.height = value;
    }

    public StyleEnum<Position> Positioning
    {
        get => healthContainer.style.position;
        set => healthContainer.style.position = value;
    }

    public Vector2 ScreenPosition
    {
        set
        {
            var panelPos = RuntimePanelUtils.ScreenToPanel(
                healthContainer.panel,
                value
            );

            healthContainer.style.left = panelPos.x - Width.value.value * 0.5f;
            healthContainer.style.top = panelPos.y - Height.value.value;
        }
    }

    //
    //  ######  ######## ######## ##     ## ########
    // ##    ## ##          ##    ##     ## ##     ##
    // ##       ##          ##    ##     ## ##     ##
    //  ######  ######      ##    ##     ## ########
    //       ## ##          ##    ##     ## ##
    // ##    ## ##          ##    ##     ## ##
    //  ######  ########    ##     #######  ##
    //

    public void Setup(VisualElement hC, HitPoints hp)
    {
        healthContainer = hC;
        healthBar = hC.Q<VisualElement>("Bar");
        damageBar = hC.Q<VisualElement>("Damage");
        label = hC.Q<Label>("HPLabel");
        this.hp = hp;

        hp.OnDamaged += OnDamaged;
        hp.OnDestroyed += () =>
        {
            hp.OnDamaged -= OnDamaged;
        };
    }

    public void CreateFromRoot(VisualElement panelRoot, HitPoints hp)
    {
        var hC = healthBarUxml.Instantiate();
        panelRoot.Add(hC);

        Setup(hC, hp);
    }

    public void UpdateHealthbar()
    {
        if (healthBar == null)
            return;
        label.text = $"{Mathf.Round(hp.Current)}|{hp.Max}";
        float hpPercent =
            hp.Max > 0 ? Mathf.Clamp01(hp.Current / hp.Max) * 100f : 0f;

        healthBar.style.width = Length.Percent(hpPercent);

        float dmgPercent =
            hp.Max > 0 ? Mathf.Clamp01(recentDamage / hp.Max) * 100f : 0f;
        damageBar.style.width = Length.Percent(dmgPercent);

        if (currentCooldown > 0)
        {
            currentCooldown -= Time.deltaTime;
            if (currentCooldown <= 0)
            {
                recentDamage = 0;

                damageBar.style.width = Length.Percent(0);
            }
        }
    }

    public void OnDamaged(float amount, IHittableObject source)
    {
        recentDamage += amount;
        currentCooldown = DamageDisplayCooldownSec;
    }
}
