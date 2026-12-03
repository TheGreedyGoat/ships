using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerGUI : MonoBehaviour, IGamePlayEventListener<RequestPlayerGUI>
{
    [SerializeField]
    private PanelRenderer panelRenderer;
    public PanelRenderer PanelRenderer => panelRenderer;

    [SerializeField]
    HealthBarController hbController;

    // HitPoints hp => PlayerInputManager.Instance.Ship.HP;

    bool guiSetup = false;

    private void OnEnable()
    {
        hbController = new();
        panelRenderer = GetComponent<PanelRenderer>();
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
        GameplayEventBus.Register<RequestPlayerGUI>(this);
    }

    private void OnDisable()
    {
        GameplayEventBus.UnregisterAllOf(this);
    }

    void OnUIReload(
        PanelRenderer renderer,
        VisualElement rootElement,
        int version
    )
    {
        // new Requ
        // hbController.SetHealthBar(rootElement, hp);
        UpdateHealthGUI();
        new EventPlayerGUIReload(renderer, rootElement, version).Raise();
    }

    void Update()
    {
        UpdateHealthGUI();
    }

    void UpdateHealthGUI()
    {
        hbController.UpdateHealthbar();
    }

    public void OnGameplayEvent(RequestPlayerGUI gameplayEvent)
    {
        gameplayEvent.Respond(this);
    }
}
