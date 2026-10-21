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
            Health health = other.gameObject.GetComponentInParent<Health>();
            if (health != null)
                health.TakeDamage(_damage);

            Destroy(gameObject);
        }
    }
}
