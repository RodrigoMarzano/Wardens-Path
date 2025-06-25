using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bolt : Projectile
{
    [HideInInspector] public float projectileVelocity;
    private Rigidbody rb;
    private Transform target;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void FixedUpdate()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 aimPoint = target.position + Vector3.up * (target.lossyScale.y / 2);
        Vector3 direction = (aimPoint - transform.position).normalized;
        rb.velocity = direction * projectileVelocity;
        transform.LookAt(aimPoint);
    }
    public void InitializeBolt(float dmg, Transform _target, float projectileVel)
    {
        damage = dmg;
        target = _target;
        projectileVelocity = projectileVel;
    }
    private void OnTriggerEnter(Collider other)
    {
        other.TryGetComponent<EnemyHealth>(out EnemyHealth enemy);
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
