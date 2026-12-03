using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.UIElements;

[Serializable]
public class HealthBarController
    : IGamePlayEventListener<EventAttack>,
        IGamePlayEventListener<EventDisabled>
{
    private VisualElement healthContainer;
    private VisualElement root;
    private VisualElement healthBar;
    private VisualElement damageBar;
    private Label label;

    [
        SerializeField,
        Range(0, 5),
        Tooltip(
            "The amount of time the yellow damage indicator on the healthbar is shown"
        )
    ]
    float damageBarCooldownSec = 5f;

    private float recentDamageBar = 0;
    private float currentCooldown;

    HitPoints hp;

    //
    //  ######  ######## ######## ##     ## ########
    // ##    ## ##          ##    ##     ## ##     ##
    // ##       ##          ##    ##     ## ##     ##
    //  ######  ######      ##    ##     ## ########
    //       ## ##          ##    ##     ## ##
    // ##    ## ##          ##    ##     ## ##
    //  ######  ########    ##     #######  ##
    //

    public VisualElement SetHealthBar(VisualElement hC, HitPoints hp)
    {
        healthContainer = hC;
        healthBar = hC.Q<VisualElement>("Bar");
        damageBar = hC.Q<VisualElement>("Damage");
        label = hC.Q<Label>("HPLabel");
        this.hp = hp;
#pragma warning disable CS0252 // Possible unintended reference comparison; left hand side needs cast
        GameplayEventBus.Register<EventAttack>(
            this,
            evt => evt.info.victim == hp
        );
#pragma warning restore CS0252 // Possible unintended reference comparison; left hand side needs cast
#pragma warning disable CS0252 // Possible unintended reference comparison; left hand side needs cast
        GameplayEventBus.Register<EventDisabled>(this, evt => evt.victim == hp);
#pragma warning restore CS0252 // Possible unintended reference comparison; left hand side needs cast
        return hC;
    }

    public VisualElement CreateHealthbar(HitPoints hp)
    {
        var hC = GlobalValues.Instance.HealthBarUxml.Instantiate();
        return SetHealthBar(hC, hp);
    }

    public void UpdateHealthbar()
    {
        UpdateRecentDamages();
        if (healthBar == null)
            return;
        label.text = $"{Mathf.Round(hp.Current)}|{hp.Max}";
        float hpPercent =
            hp.Max > 0 ? Mathf.Clamp01(hp.Current / hp.Max) * 100f : 0f;

        healthBar.style.width = Length.Percent(hpPercent);

        float dmgPercent =
            hp.Max > 0 ? Mathf.Clamp01(recentDamageBar / hp.Max) * 100f : 0f;
        damageBar.style.width = Length.Percent(dmgPercent);
    }

    private void UpdateRecentDamages()
    {
        // bar indicator
        if (currentCooldown > 0)
        {
            currentCooldown -= Time.deltaTime;
            if (currentCooldown <= 0)
            {
                recentDamageBar = 0;

                damageBar.style.width = Length.Percent(0);
            }
        }
    }

    public void OnDamaged(float amount, IHittableObject source, bool critical)
    {
        // bar indicator
        recentDamageBar += amount;
        currentCooldown = damageBarCooldownSec;
    }

    public void OnDisabled()
    {
        GameplayEventBus.Unregister<EventAttack>(this);
        GameplayEventBus.Unregister<EventDisabled>(this);
        healthContainer.parent.Remove(healthContainer);
    }

    public void OnGameplayEvent(EventAttack gameplayEvent)
    {
        if (gameplayEvent.info.victim is HitPoints vHP && vHP == hp)
        {
            OnDamaged(
                gameplayEvent.info.damage,
                gameplayEvent.info.attacker,
                gameplayEvent.info.critical
            );
        }
    }

    public void OnGameplayEvent(EventDisabled gameplayEvent)
    {
        if (gameplayEvent.victim is HitPoints vHP && vHP == hp)
        {
            OnDisabled();
        }
    }
}
