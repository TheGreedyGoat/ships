using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

public class ShipCondition : ScriptableObject
{
    float maxHP;
    float currentHitpoints;

    //  ######   ######## ########
    // ##    ##  ##          ##
    // ##        ##          ##
    // ##   #### ######      ##
    // ##    ##  ##          ##
    // ##    ##  ##          ##
    //  ######   ########    ##
    //
    //   ####        ######  ######## ########
    //  ##  ##      ##    ## ##          ##
    //   ####       ##       ##          ##
    //  ####         ######  ######      ##
    // ##  ## ##          ## ##          ##
    // ##   ##      ##    ## ##          ##
    //  ####  ##     ######  ########    ##
    //

    public void Init(float maxhp)
    {
        maxHP = maxhp;
        currentHitpoints = maxhp;
    }

    public float CurrentHitpoints => currentHitpoints;

    public void TakeDamage(float damage)
    {
        currentHitpoints -= damage;
        currentHitpoints = Mathf.Clamp(currentHitpoints, 0, maxHP);
    }

    [CreateProperty]
    public Length HealthWidth => Length.Percent(currentHitpoints / maxHP * 100);
}
