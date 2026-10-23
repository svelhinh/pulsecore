using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
public abstract class Enemy : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform _target;

    public Transform Target { get => _target; set => _target = value; }

    [Header("Attack")]
    [SerializeField] protected float attackCooldown = 1f;

    protected NavMeshAgent agent;

    protected float nextAttackTime;

    protected Health health;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();
    }

    protected virtual void Update()
    {
        if (health.IsDead)
        {
            OnDie();
            return;
        }
    }

    protected void OnDie()
    {
        Destroy(gameObject);
    }
}
