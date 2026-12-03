using System;
using UnityCommunity.UnitySingleton;
using UnityEngine;

public class DebugManager : MonoSingleton<DebugManager>
{
    public bool LogEventRegistrations = false;

    public void EnableRegistrationLogForSingleAction(Action action)
    {
        var tmp = LogEventRegistrations;
        LogEventRegistrations = true;

        action();
        LogEventRegistrations = tmp;
    }
}
