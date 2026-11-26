using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.UIElements;

[Serializable]
public class HealthBarController
{
    [SerializeField]
    private VisualTreeAsset damageIndicator;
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

    [
        SerializeField,
        Range(0, 1),
        Tooltip(
            "The amount of time incoming damage will be combined to be displayed as one"
        )
    ]
    private float damageNumberCooldownSec = 0.1f;

    private class DamageTrackerBySource
    {
        public IHittableObject source;
        public float damage = 0;
        public float timeLeft = 0;
        public bool critical = false;
    }

    [SerializeField]
    private float damageNumberLifetimeSec = 2;

    [SerializeField]
    private float damageNumberRaisingSpeedUpS = 0.1f;

    private class VisibleDamageNumber
    {
        public WorldSpaceGUIElement element;
        public float lifeTime = 0;

        // public float elevation = 0;
        Vector3 position = Vector3.zero;
    }

    private List<DamageTrackerBySource> trackers;
    private List<VisibleDamageNumber> visibleDamageNumbers;

    [SerializeField]
    VisualTreeAsset healthBarUxml;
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

        hp.OnDamaged += OnDamaged;
        hp.OnDestroyed += OnDestroyed;
        return hC;
    }

    public VisualElement CreateHealthbar(HitPoints hp)
    {
        var hC = healthBarUxml.Instantiate();
        SetHealthBar(hC, hp);
        return healthContainer;
    }

    public void UpdateHealthbar()
    {
        UpdateVisibleNumbers();
        UpdateRecentDamages();
        if (healthBar == null)
            return;
        if (hp.IsDestroyed)
            return;
        label.text = $"{Mathf.Round(hp.Current)}|{hp.Max}";
        float hpPercent =
            hp.Max > 0 ? Mathf.Clamp01(hp.Current / hp.Max) * 100f : 0f;

        healthBar.style.width = Length.Percent(hpPercent);

        float dmgPercent =
            hp.Max > 0 ? Mathf.Clamp01(recentDamageBar / hp.Max) * 100f : 0f;
        damageBar.style.width = Length.Percent(dmgPercent);
    }

    private void UpdateVisibleNumbers()
    {
        if (visibleDamageNumbers == null)
            return;
        for (int i = visibleDamageNumbers.Count - 1; i >= 0; i--)
        {
            var visNum = visibleDamageNumbers[i];
            visNum.lifeTime -= Time.deltaTime;

            if (visNum.lifeTime <= 0)
            {
                root.Remove(visNum.element.child);
                visibleDamageNumbers.RemoveAt(i);
            }
            else
            {
                visNum.element.WorldPosition +=
                    Vector3.up * damageNumberRaisingSpeedUpS * Time.deltaTime;
            }
        }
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
        if (trackers == null)
            return;
        for (int i = trackers.Count - 1; i >= 0; i--)
        {
            var t = trackers[i];
            t.timeLeft -= Time.deltaTime;
            if (t.timeLeft <= 0)
            {
                SpawnDamageNumber(t);
                trackers.RemoveAt(i);
            }
        }
    }

    private void SpawnDamageNumber(DamageTrackerBySource tracker)
    {
        root ??= healthBar.panel.visualTree;
        float amount = tracker.damage;
        if (damageIndicator == null)
            return;
        var indicator = damageIndicator.Instantiate();
        root.Add(indicator);
        visibleDamageNumbers ??= new();
        var label = indicator.Q<Label>();
        label.text = amount.ToString("0.0", CultureInfo.InvariantCulture);
        label.style.color = tracker.critical ? Color.red : Color.yellow;
        float maxSpawnOffset = 2.5f;
        visibleDamageNumbers.Add(
            new VisibleDamageNumber
            {
                element = new WorldSpaceGUIElement()
                {
                    child = indicator,
                    Positioning = Position.Absolute,
                    Width = 100,
                    Height = 40,
                    WorldPosition =
                        hp.GetPosition()
                        + new Vector3(
                            UnityEngine.Random.Range(
                                -maxSpawnOffset,
                                maxSpawnOffset
                            ),
                            UnityEngine.Random.Range(
                                -maxSpawnOffset,
                                maxSpawnOffset
                            ),
                            UnityEngine.Random.Range(
                                -maxSpawnOffset,
                                maxSpawnOffset
                            )
                        ),
                },
                lifeTime = damageNumberLifetimeSec,
            }
        );
    }

    public void OnDamaged(float amount, IHittableObject source, bool critical)
    {
        // bar indicator
        recentDamageBar += amount;
        currentCooldown = damageBarCooldownSec;

        // numbers
        trackers ??= new();
        bool found = false;
        DamageTrackerBySource tracker = null;
        foreach (var t in trackers)
        {
            if (t.source == source && t.critical == critical)
            {
                tracker = t;
                found = true;
                break;
            }
        }

        tracker ??= new()
        {
            source = source,
            timeLeft = damageNumberCooldownSec,
            critical = critical,
        };
        if (!found)
        {
            trackers.Add(tracker);
        }

        tracker.damage += amount;
    }

    public void OnDestroyed()
    {
        hp.OnDamaged -= OnDamaged;
        hp.OnDestroyed -= OnDestroyed;
        healthContainer.parent.Remove(healthContainer);
    }
}
