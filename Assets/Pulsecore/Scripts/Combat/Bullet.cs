using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private int _damage = 10;
    [SerializeField] private string _ignoreTag = "Player";

    [SerializeField] private GameObject _impactEffect;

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

        if (_impactEffect != null && (health == null || !health.IsDead))
        {
            var closestPoint = other.ClosestPoint(transform.position);
            Instantiate(_impactEffect, closestPoint + Vector3.up * 0.2f, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
