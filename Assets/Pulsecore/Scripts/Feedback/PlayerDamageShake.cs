using Unity.Cinemachine;
using UnityEngine;

public class PlayerDamageShake : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private CinemachineImpulseSource _impulseSource;

    [SerializeField] private float _shakeMagnitude = 0.2f;

    private void OnEnable()
    {
        _health.OnDamaged += OnDamaged;
    }

    private void OnDisable()
    {
        _health.OnDamaged -= OnDamaged;
    }

    private void OnDamaged()
    {
        _impulseSource.GenerateImpulse(_shakeMagnitude);
    }
}
