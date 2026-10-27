using UnityEngine;

public class PlayerDamageAudio : MonoBehaviour
{
    [SerializeField] private Health _health;

    [Header("Audio")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _damageClip;

    private void OnEnable()
    {
        _health.OnDamaged += OnDamage;
    }

    private void OnDisable()
    {
        _health.OnDamaged -= OnDamage;
    }

    private void OnDamage()
    {
        if (_damageClip != null && _audioSource != null)
            _audioSource.PlayOneShot(_damageClip);
    }
}
