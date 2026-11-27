using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]
public class DamageNumberController : IGamePlayEventListener<EventAttack>
{
    [SerializeField]
    private VisualTreeAsset damageIndicator;

    public IHittableObject hp;

    public VisualElement root;

    [
        SerializeField,
        Range(0, 1),
        Tooltip(
            "The amount of time incoming damage will be combined to be displayed as one"
        )
    ]
    private float damageNumberCooldownSec = 0.1f;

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

    private class DamageTrackerBySource
    {
        public IHittableObject source;
        public float damage = 0;
        public float timeLeft = 0;
        public bool critical = false;
    }

    private List<DamageTrackerBySource> trackers;
    private List<VisibleDamageNumber> visibleDamageNumbers;

    public void Setup()
    {
        GameplayEventBus.Register<EventAttack>(
            this,
            evt => evt.info.victim == hp
        );
    }

    public void Update()
    {
        UpdateRecentDamages();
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

    private void SpawnDamageNumber(DamageTrackerBySource tracker)
    {
        // root ??= healthBar.panel.visualTree;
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

    private void UpdateRecentDamages()
    {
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

    public void OnDamaged(float amount, IHittableObject source, bool critical)
    {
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

    public void OnGameplayEvent(EventAttack gameplayEvent)
    {
        var dmgInfo = gameplayEvent.info;
        OnDamaged(dmgInfo.damage, dmgInfo.attacker, dmgInfo.critical);
    }
}
