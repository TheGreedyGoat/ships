using UnityEngine;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.UIElements;

public class WorldSpaceGUIElement
{
    private VisualElement _child;

    public VisualElement child
    {
        get => _child;
        set
        {
            _child = value;
            _child.style.position = Position.Absolute;
        }
    }
    public StyleEnum<DisplayStyle> Display
    {
        get => child.style.display;
        set => child.style.display = value;
    }

    public StyleLength Width
    {
        get => child.style.width;
        set => child.style.width = value;
    }
    public StyleLength Height
    {
        get => child.style.height;
        set => child.style.height = value;
    }

    public StyleEnum<Position> Positioning
    {
        get => child.style.position;
        set => child.style.position = value;
    }

    private Vector2 ScreenPosition
    {
        set
        {
            var panelPos = RuntimePanelUtils.ScreenToPanel(child.panel, value);

            child.style.left = panelPos.x - Width.value.value * 0.5f;
            child.style.top = panelPos.y - Height.value.value;
        }
    }
    private Vector3 worldPos = Vector3.zero;
    public Vector3 WorldPosition
    {
        get => worldPos;
        set
        {
            worldPos = value;

            var screenPoint = Camera.main.WorldToScreenPoint(value);
            if (screenPoint.z <= 0)
            {
                child.style.display = DisplayStyle.None;
                return;
            }
            child.style.display = DisplayStyle.Flex;

            var screenPos = new Vector2(
                screenPoint.x,
                Screen.height - screenPoint.y
            );

            ScreenPosition = screenPos;
        }
    }
}
