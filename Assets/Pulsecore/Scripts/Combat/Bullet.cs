using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private int _damage = 10;
    [SerializeField] private string _ignoreTag = "Player";

    [SerializeField] private GameObject _impactEffect;

    [Header("Audio")]
    [SerializeField] private AudioClip _hitClip;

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

        if (_hitClip != null && !target.CompareTag("Player") && (health == null || !health.IsDead))
            AudioSource.PlayClipAtPoint(_hitClip, transform.position, 0.15f);

        if (_impactEffect != null && (health == null || !health.IsDead))
        {
            var closestPoint = other.ClosestPoint(transform.position);
            Instantiate(_impactEffect, closestPoint + Vector3.up * 0.2f, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
