using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerGUI : MonoBehaviour
{
    [SerializeField]
    PanelRenderer panelRenderer;

    VisualElement GUIHealth;

    HitPoints hp => Player.Instance.Ship.HP;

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
        GUIHealth = rootElement.Q<VisualElement>("Bar");

        UpdateHealthGUI();
    }

    void Update()
    {
        UpdateHealthGUI();
    }

    void UpdateHealthGUI()
    {
        if (GUIHealth == null)
            return;
        float percent =
            hp.Max > 0 ? Mathf.Clamp01(hp.Current / hp.Max) * 100f : 0f;

        GUIHealth.style.width = Length.Percent(percent);
    }
}
