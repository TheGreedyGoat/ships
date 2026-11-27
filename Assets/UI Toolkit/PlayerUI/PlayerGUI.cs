using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerGUI : MonoBehaviour
{
    [SerializeField]
    PanelRenderer panelRenderer;

    [SerializeField]
    HealthBarController hbController;

    HitPoints hp => PlayerInputManager.Instance.Ship.HP;

    bool guiSetup = false;

    private void OnEnable()
    {
        hbController = new();
        GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(
        PanelRenderer renderer,
        VisualElement rootElement,
        int version
    )
    {
        hbController.SetHealthBar(rootElement, hp);
        UpdateHealthGUI();
    }

    void Update()
    {
        UpdateHealthGUI();
    }

    void UpdateHealthGUI()
    {
        hbController.UpdateHealthbar();
    }
}
