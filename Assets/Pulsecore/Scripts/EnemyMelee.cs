using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMelee : MonoBehaviour
{
    [SerializeField] private Transform _target;

    [SerializeField] private float _attackRange = 1.75f;
    [SerializeField] private float _attackCooldown = 1f;
    [SerializeField] private int _attackDamage = 10;

    private NavMeshAgent _agent;

    private float _nextAttackTime;

    private Health _health;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _health = GetComponent<Health>();
    }

    private void Update()
    {
        if (_health.IsDead)
        {
            OnDie();
            return;
        }

        if (_target != null)
        {
            if (Vector3.Distance(transform.position, _target.position) <= _attackRange)
            {
                _agent.isStopped = true;

                if (Time.time >= _nextAttackTime)
                {
                    Health health = _target.GetComponentInParent<Health>();
                    if (health != null)
                        health.TakeDamage(_attackDamage);

                    _nextAttackTime = Time.time + _attackCooldown;
                }
            }
            else
            {
                _agent.isStopped = false;
                _agent.SetDestination(_target.position);
            }
        }
    }

    private void OnDie()
    {
        Destroy(gameObject);
    }
}
