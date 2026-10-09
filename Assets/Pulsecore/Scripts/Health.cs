using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int _maxHealth = 100;

    private int _currentHealth;

    private void Start()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(int amount)
    {
        _currentHealth = Mathf.Max(_currentHealth - amount, 0);

        if (_currentHealth == 0)
            Die();
        else
            Debug.Log($"{gameObject.name} took {amount} damage. {_currentHealth} health remaining.");
    }

    private void Die()
    {
        Debug.Log($"{gameObject.name} died");
    }
}
