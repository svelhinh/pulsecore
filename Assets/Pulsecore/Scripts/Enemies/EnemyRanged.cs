using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyRanged : MonoBehaviour
{
    [SerializeField] private Transform _target;

    [SerializeField] private float _preferredDistance = 7f;
    [SerializeField] private float _minimumDistance = 4f;
    [SerializeField] private float _rotationSpeed = 360f;

    [SerializeField] private float _attackCooldown = 1f;
    [SerializeField] private int _attackDamage = 10;

    private NavMeshAgent _agent;

    private float _nextAttackTime;

    private Health _health;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _health = GetComponent<Health>();

        _agent.updateRotation = false;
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
            LookAtTarget();

            float distance = Vector3.Distance(transform.position, _target.position);

            if (distance <= _preferredDistance && distance >= _minimumDistance)
            {
                _agent.isStopped = true;

                Attack();
            }
            else if (distance > _preferredDistance)
            {
                _agent.isStopped = false;
                _agent.SetDestination(_target.position);
            }
            else
            {
                Attack();

                Vector3 retreatDirection = transform.position - _target.position;
                retreatDirection.y = 0f;

                if (retreatDirection.sqrMagnitude < 0.001f)
                    return;

                retreatDirection.Normalize();

                Vector3 retreatPosition = transform.position + retreatDirection * _minimumDistance;

                if (NavMesh.SamplePosition(retreatPosition, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                {
                    _agent.isStopped = false;
                    _agent.SetDestination(hit.position);
                }
                else
                {
                    _agent.isStopped = true;

                    //TODO: Handle no retreat position found
                }
            }
        }
    }

    private void Attack()
    {
        if (Time.time >= _nextAttackTime)
        {
            Health health = _target.GetComponentInParent<Health>();
            if (health != null)
                health.TakeDamage(_attackDamage);

            _nextAttackTime = Time.time + _attackCooldown;
        }
    }

    private void OnDie()
    {
        Destroy(gameObject);
    }

    private void LookAtTarget()
    {
        Vector3 direction = _target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }
}
