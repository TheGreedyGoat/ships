using System;

[Serializable]
public class CombatStyle
{
    public AttackMode AttackMode;
}

public enum AttackMode
{
    Broadside,
    Ram,
}
