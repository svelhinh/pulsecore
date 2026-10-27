using System.Collections.Generic;
using UnityEngine;

public class DamageFlash : MonoBehaviour
{
    [SerializeField] private Material _flashMaterial;
    [SerializeField] private float _flashDuration = 0.1f;

    [SerializeField] private Health _health;

    private Material[] _originalMaterials;
    private Renderer[] _renderers;

    private void Awake()
    {
        _renderers = GetComponentsInChildren<Renderer>();
        _originalMaterials = new Material[_renderers.Length];
        for (int i = 0; i < _renderers.Length; i++)
            _originalMaterials[i] = _renderers[i].sharedMaterial;
    }

    private void OnEnable()
    {
        _health.OnDamaged += Flash;
    }

    private void OnDisable()
    {
        _health.OnDamaged -= Flash;
    }

    public void Flash()
    {
        for (int i = 0; i < _renderers.Length; i++)
            _renderers[i].sharedMaterial = _flashMaterial;

        CancelInvoke(nameof(ResetMaterial));
        Invoke(nameof(ResetMaterial), _flashDuration);
    }

    private void ResetMaterial()
    {
        for (int i = 0; i < _renderers.Length; i++)
            _renderers[i].sharedMaterial = _originalMaterials[i];
    }
}
