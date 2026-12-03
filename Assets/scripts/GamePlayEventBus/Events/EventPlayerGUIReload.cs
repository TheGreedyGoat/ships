using UnityEngine.UIElements;

public class EventPlayerGUIReload : IGameplayEvent
{
    public PanelRenderer renderer;
    public VisualElement rootElement;
    public int version;

    public EventPlayerGUIReload(
        PanelRenderer renderer,
        VisualElement rootElement,
        int version
    )
    {
        this.renderer = renderer;
        this.rootElement = rootElement;
        this.version = version;
    }
}
