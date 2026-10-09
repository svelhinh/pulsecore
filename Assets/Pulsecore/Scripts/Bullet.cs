using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private int _damage = 10;

    void Start()
    {
        Destroy(gameObject, 1f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player"))
        {
            if (other.gameObject.TryGetComponent<Health>(out var health))
                health.TakeDamage(_damage);

            Destroy(gameObject);
        }
    }
}
