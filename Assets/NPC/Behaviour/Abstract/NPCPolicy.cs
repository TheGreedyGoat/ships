using StatePattern;
using UnityEngine;

/// <summary>
/// Describes how the NPC is currently behaving towards the player
/// </summary>
public enum NPCStance
{
    Aggressive,
    Neutral,
    Friendly,
}

/// <summary>
/// Determines how the NPC behaves initially and how to react to certain events (eg being attacked)
/// </summary>
public abstract class NPCPolicy : MonoContext<NPCGoal>
{
    [SerializeField]
    public NPCGoal InitialGoal;

    public override NPCGoal ActiveState
    {
        get => base.ActiveState;
        set
        {
            if (value == ActiveState)
                return;
            var oldState = ActiveState;
            value.enabled = true;
            base.ActiveState = value;
            if (oldState != null)
                oldState.enabled = false;
        }
    }

    // IHittableObject

    public override void InitializeStates()
    {
        if (InitialGoal == null)
        {
            throw new("This policy has no initial state");
        }
        if (InitialGoal.gameObject != gameObject)
        {
            throw new(
                "Goals have to be attached to the same GameObject as their policy"
            );
        }
        foreach (var goal in GetComponents<NPCGoal>())
        {
            goal.enabled = false;
        }
        ActiveState = InitialGoal;
        ActiveState.Setup();

        GetComponent<Ship>()?.SubscribeDamage(OnDamaged);
    }

    public abstract void OnDamaged(
        float amount,
        IHittableObject source,
        bool critical
    );

    void OnDestroy()
    {
        GetComponent<Ship>()?.UnsubscribeDamage(OnDamaged);
    }
}
