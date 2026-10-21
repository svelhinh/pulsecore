using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private int _damage = 10;
    [SerializeField] private string _ignoreTag = "Player";

    void Start()
    {
        Destroy(gameObject, 1f);
    }

    private void OnTriggerEnter(Collider other)
    {
        Health health = other.GetComponentInParent<Health>();

        GameObject target = health != null
            ? health.gameObject
            : other.gameObject;

        if (target.CompareTag(_ignoreTag))
            return;

        if (health != null)
            health.TakeDamage(_damage);

        Destroy(gameObject);
    }
}
