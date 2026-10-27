using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class GameplayHUD : MonoBehaviour
{
    [SerializeField] private Health _playerHealth;
    [SerializeField] private WaveManager _waveManager;

    private PanelRenderer _panelRenderer;

    private ProgressBar _healthBar;
    private Label _healthLabel;

    private Label _waveLabel;
    private Label _enemiesLabel;

    private void Awake()
    {
        _panelRenderer = GetComponent<PanelRenderer>();
        _panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void Start()
    {
        RefreshHealth();
    }

    void OnEnable()
    {
        _playerHealth.OnHealthChanged += RefreshHealth;
        _waveManager.OnWaveChanged += RefreshWave;
        _waveManager.OnEnemiesCountChanged += RefreshEnemies;
    }

    void OnDisable()
    {
        _playerHealth.OnHealthChanged -= RefreshHealth;
        _waveManager.OnWaveChanged -= RefreshWave;
        _waveManager.OnEnemiesCountChanged -= RefreshEnemies;
    }

    void OnDestroy()
    {
        _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        _healthBar = root.Q<ProgressBar>("health-bar");
        _healthLabel = root.Q<Label>("health-label");

        _waveLabel = root.Q<Label>("wave-label");
        _enemiesLabel = root.Q<Label>("enemies-label");

        RefreshHealth();
        RefreshWave();
        RefreshEnemies();
    }

    private void RefreshHealth()
    {
        if (_healthBar == null || _healthLabel == null) return;

        _healthBar.highValue = _playerHealth.MaxHealth;
        _healthBar.value = _playerHealth.CurrentHealth;

        _healthLabel.text = $"HEALTH {_playerHealth.CurrentHealth}/{_playerHealth.MaxHealth}";
    }

    private void RefreshWave()
    {
        if (_waveLabel == null) return;

        _waveLabel.text = $"WAVE {_waveManager.CurrentWave}/{_waveManager.TotalWaves}";
    }

    private void RefreshEnemies()
    {
        if (_enemiesLabel == null) return;

        _enemiesLabel.text = $"ENEMIES {_waveManager.ActiveEnemiesCount}";
    }
}
