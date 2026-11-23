using System.Numerics;

class NPCPassive : NPCGoal
{
    public override void InitializeStates()
    {
        ActiveState = new StatePassive();
        DesiredHeading = MyUtility.RandomDirectionXZ;
    }
}
