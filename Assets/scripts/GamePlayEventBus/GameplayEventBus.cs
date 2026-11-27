using System;
using System.Collections.Generic;
using System.Linq;

// source: https://www.youtube.com/watch?v=331VOCEVUOo

public static class GameplayEventBus
{
    private static readonly Dictionary<
        Type,
        List<ListenerRegistration>
    > _listeners = new();

    private class ListenerRegistration
    {
        public object listener;
        public Func<IGameplayEvent, bool> condition;
    }

    public static void Register<T>(
        object listener,
        Func<T, bool> condition = null
    )
        where T : IGameplayEvent
    {
        var type = typeof(T);
        if (!_listeners.TryGetValue(type, out var list))
        {
            list = new List<ListenerRegistration>();
            _listeners[type] = list;
        }
        if (
            list.Where(
                    (r) =>
                    {
                        return r.listener == listener;
                    }
                )
                .ToList()
                .Count == 0
        )
        {
            Func<IGameplayEvent, bool> eventCondition = e =>
                e is T typedEvent && (condition?.Invoke(typedEvent) ?? true);
            list.Add(new() { listener = listener, condition = eventCondition });
        }
    }

    public static void Unregister<T>(object listener)
        where T : IGameplayEvent
    {
        var type = typeof(T);
        if (_listeners.TryGetValue(type, out var list))
        {
            var found = list.Where(r => r.listener == listener).ToList();
            foreach (var result in found)
            {
                list.Remove(result);
            }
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
            var found = snapshot[i].Where(r => r.listener == listener).ToList();
            foreach (var result in found)
            {
                snapshot[i].Remove(result);
            }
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
            var registration = snapshot[i];
            if (
                registration.listener is IGamePlayEventListener<T> typed
                && registration.condition(gameplayEvent)
            )
            {
                typed.OnGameplayEvent(gameplayEvent);
            }
        }
    }

    static void Clear() => _listeners.Clear();

#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
    private static void HookPlayModeExit()
    {
        UnityEditor.EditorApplication.playModeStateChanged -=
            OnPlayModeStateChanged;
        UnityEditor.EditorApplication.playModeStateChanged +=
            OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(
        UnityEditor.PlayModeStateChange state
    )
    {
        if (state == UnityEditor.PlayModeStateChange.ExitingPlayMode)
            Clear();
    }
#endif
}

public static class GameplayEventExtensions
{
    public static void Raise<T>(this T gameplayEvent)
        where T : IGameplayEvent
    {
        GameplayEventBus.Raise(gameplayEvent);
    }
}
