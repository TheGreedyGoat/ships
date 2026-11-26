using System;
using System.Collections.Generic;
using System.Linq;

// source: https://www.youtube.com/watch?v=331VOCEVUOo

public static class GameplayEventBus
{
    private static readonly Dictionary<Type, List<object>> _listeners = new();

    public static void Register<T>(object listener)
        where T : IGameplayEvent
    {
        var type = typeof(T);
        if (!_listeners.TryGetValue(type, out var list))
        {
            list = new List<object>();
            _listeners[type] = list;
        }
        if (!list.Contains(listener))
        {
            list.Add(listener);
        }
    }

    public static void Unregister<T>(object listener)
        where T : IGameplayEvent
    {
        var type = typeof(T);
        if (_listeners.TryGetValue(type, out var list))
        {
            list.Remove(listener);
        }
    }

    /// <summary>
    /// Not tested yet!
    /// </summary>
    /// <param name="listener"></param>
    public static void UnregisterAllOf(object listener)
    {
        var registrations = _listeners.Values.Where(
            (l) => l.Contains(listener)
        );
        var snapshot = registrations.ToArray();

        for (int i = 0; i < snapshot.Length; i++)
        {
            snapshot[i].Remove(listener);
        }
    }

    public static void Raise<T>(T gameplayEvent)
        where T : IGameplayEvent
    {
        var type = typeof(T);
        if (!_listeners.TryGetValue(type, out var list))
            return;

        var snapshot = list.ToArray();
        for (int i = 0; i < snapshot.Length; i++)
        {
            if (snapshot[i] is IGamePlayEventListener<T> typed)
            {
                typed.OnGameplayEvent(gameplayEvent);
            }
        }
    }
}
