using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    // Health
    [SerializeField] private int _maxHealth = 100;

    private int _currentHealth;
    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;

    public event Action OnHealthChanged;

    // Death
    private bool _isDead = false;
    public bool IsDead => _isDead;
    public event Action OnDied;


    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (_isDead || amount <= 0)
            return;

#if DEBUG
        if (DevMode.Enabled)
        {
            if (CompareTag("Player"))
                return;

            if (TryGetComponent<Enemy>(out _))
                amount = _currentHealth;
        }
#endif

        _currentHealth = Mathf.Max(_currentHealth - amount, 0);

        if (_currentHealth == 0)
            Die();

        OnHealthChanged?.Invoke();
    }

    private void Die()
    {
        Debug.Log($"{gameObject.name} died");
        _isDead = true;

        OnDied?.Invoke();
    }
}
