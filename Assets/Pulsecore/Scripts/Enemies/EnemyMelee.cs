using UnityEngine;

public class EnemyMelee : Enemy
{
    [Header("Attack")]
    [SerializeField] private float _attackRange = 1.75f;
    [SerializeField] private int _attackDamage = 10;


    protected override void Update()
    {
        base.Update();

        if (Target != null)
        {
            if (Vector3.Distance(transform.position, Target.position) <= _attackRange)
            {
                agent.isStopped = true;

                if (Time.time >= nextAttackTime)
                {
                    Health health = Target.GetComponentInParent<Health>();
                    if (health != null)
                        health.TakeDamage(_attackDamage);

                    nextAttackTime = Time.time + attackCooldown;
                }
            }
            else
            {
                agent.isStopped = false;
                agent.SetDestination(Target.position);
            }
        }
    }
}
