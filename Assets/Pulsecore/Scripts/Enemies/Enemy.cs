using System;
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

    [Header("Death")]
    [SerializeField] protected GameObject _deathEffect;

    [Header("Audio")]
    [SerializeField] private AudioClip _deathClip;

    public event Action<Enemy> OnDieEvent;

    protected NavMeshAgent agent;

    protected float nextAttackTime;

    protected Health health;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();
    }

    private void Update()
    {
        if (health.IsDead)
        {
            OnDie();
            return;
        }

        UpdateBehaviour();
    }

    protected abstract void UpdateBehaviour();

    protected virtual void OnDie()
    {
        OnDieEvent?.Invoke(this);

        if (_deathEffect != null)
            Instantiate(_deathEffect, transform.position + Vector3.up * 0.2f, Quaternion.identity);

        if (_deathClip != null)
            AudioSource.PlayClipAtPoint(_deathClip, transform.position, 1f);

        Destroy(gameObject);
    }
}
