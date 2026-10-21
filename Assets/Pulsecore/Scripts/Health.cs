using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int _maxHealth = 100;

    private int _currentHealth;
    private bool _isDead = false;

    public bool IsDead => _isDead;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (_isDead || amount <= 0)
            return;

        _currentHealth = Mathf.Max(_currentHealth - amount, 0);

        Debug.Log($"{gameObject.name} took {amount} damage. {_currentHealth} health remaining.");

        if (_currentHealth == 0)
            Die();
    }

    private void Die()
    {
        Debug.Log($"{gameObject.name} died");
        _isDead = true;
    }
}
