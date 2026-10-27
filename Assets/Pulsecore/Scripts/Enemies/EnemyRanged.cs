using UnityEngine;
using UnityEngine.AI;

public class EnemyRanged : Enemy
{
    [Header("Movement")]
    [SerializeField] private float _preferredDistance = 7f;
    [SerializeField] private float _minimumDistance = 4f;
    [SerializeField] private float _rotationSpeed = 360f;


    [Header("Bullet")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float _bulletSpeed = 10f;

    [Header("Audio")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _shootClip;


    protected override void Awake()
    {
        base.Awake();

        agent.updateRotation = false;
    }

    protected override void UpdateBehaviour()
    {
        if (Target != null)
        {
            LookAtTarget();

            float distance = Vector3.Distance(transform.position, Target.position);

            if (distance <= _preferredDistance && distance >= _minimumDistance)
            {
                agent.isStopped = true;

                Attack();
            }
            else if (distance > _preferredDistance)
            {
                agent.isStopped = false;
                agent.SetDestination(Target.position);
            }
            else
            {
                Attack();

                Vector3 retreatDirection = transform.position - Target.position;
                retreatDirection.y = 0f;

                if (retreatDirection.sqrMagnitude < 0.001f)
                    return;

                retreatDirection.Normalize();

                Vector3 retreatPosition = transform.position + retreatDirection * _minimumDistance;

                if (NavMesh.SamplePosition(retreatPosition, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                {
                    agent.isStopped = false;
                    agent.SetDestination(hit.position);
                }
                else
                {
                    agent.isStopped = true;

                    //TODO: Handle no retreat position found
                }
            }
        }
    }

    private void Attack()
    {
        if (Time.time >= nextAttackTime)
        {
            var bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            var rb = bullet.GetComponent<Rigidbody>();
            rb.linearVelocity = firePoint.up * _bulletSpeed;

            nextAttackTime = Time.time + attackCooldown;

            _audioSource.PlayOneShot(_shootClip);
        }
    }

    private void LookAtTarget()
    {
        Vector3 direction = Target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }
}
