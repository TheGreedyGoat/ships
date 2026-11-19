using System.Numerics;

class NPCPassive : NPCBehaviour
{
    public override void InitializeStates()
    {
        CurrentState = new StatePassive();
        DesiredHeading = MyUtility.RandomDirectionXZ;
    }
}
