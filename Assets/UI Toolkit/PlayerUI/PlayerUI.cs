using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerUI : MonoBehaviour
{
    [SerializeField]
    PanelRenderer panelRenderer;

    VisualElement Health;

    ShipCondition playerCondition => Player.Instance.Ship.Condition;

    private void OnEnable()
    {
        GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(
        PanelRenderer renderer,
        VisualElement rootElement,
        int version
    )
    {
        print(rootElement);
        Health = rootElement.Q<VisualElement>("Health");
        Health.dataSource = playerCondition;
    }
}
