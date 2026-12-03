using UnityEngine;

public class PolicyPassiveFlee : NPCPolicy
{
    [SerializeField]
    public GoalFlee flee;

    public override void InitializeStates()
    {
        base.InitializeStates();
        flee.Setup();
    }
}
