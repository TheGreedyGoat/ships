using Unity.AI.Navigation.LowLevel;
using UnityEngine;

public class GoalFlee : NPCGoal
{
    public IHittableObject fleeFrom;
    public float MinDistance = 100;

    public ActionDisengage disengage;

    public override void InitializeStates()
    {
        if (statesInitialized)
            return;
        base.InitializeStates();
        disengage = new(fleeFrom, transform, MinDistance);
    }

    public override void ExitState() { }

    public override void UpdateState() { }
}
