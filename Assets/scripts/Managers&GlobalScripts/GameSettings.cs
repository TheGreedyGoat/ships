using UnityCommunity.UnitySingleton;
using UnityEngine;

public class GameSettings : MonoSingleton<GameSettings>
{
    [Header("Controls", order = 0)]
    [SerializeField, Range(0, 2)]
    public float CameraSensitivity;
    public bool InvertCameraPitch;

    [SerializeField, Range(0, 1)]
    public float AimingSensitivity;
    public bool InvertCannonPitch;

    /// <summary>
    /// Determines how much the weight on recieved damage is reduced per second when evaluating Aggro
    /// </summary>
    [Header("Aggro Settings")]
    [SerializeField, Range(0, 1)]
    public float AggroDamageDecayFactor = 0.01f;

    /// <summary>
    /// Determines the bonus added for an aggro target if it is the current most aggroed enemy
    /// </summary>
    public float AggroTargetBonus = 1;

    /// <summary>
    /// The amount of aggro a neutral ship has to collect towards a certain NPC to make the NPC's fleet declare war to the other fleet
    /// </summary>
    public float WarDeclarationAggroThreshold = 30;
}
