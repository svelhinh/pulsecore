using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class PlayerDamageVignette : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private float _vignetteDuration = 0.3f;
    [SerializeField] private float _vignetteMaxOpacity = 0.5f;

    private PanelRenderer _panelRenderer;
    private VisualElement _vignette;

    private bool _isShowing = false;

    private void Awake()
    {
        _panelRenderer = GetComponent<PanelRenderer>();
        _panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnDestroy()
    {
        _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        _vignette = root.Q<VisualElement>("damage-vignette");

        HideVignette();
    }

    private void OnEnable()
    {
        _health.OnDamaged += ShowVignette;
    }

    private void OnDisable()
    {
        _health.OnDamaged -= ShowVignette;
    }

    private void Update()
    {
        if (_isShowing)
        {
            _vignette.style.opacity = Mathf.MoveTowards(_vignette.style.opacity.value, 0f, _vignetteMaxOpacity / _vignetteDuration * Time.unscaledDeltaTime);

            if (_vignette.style.opacity.value <= 0f)
                HideVignette();
        }
    }

    private void ShowVignette()
    {
        _vignette.style.opacity = _vignetteMaxOpacity;

        _isShowing = true;
    }

    private void HideVignette()
    {
        _vignette.style.opacity = 0;

        _isShowing = false;
    }
}
