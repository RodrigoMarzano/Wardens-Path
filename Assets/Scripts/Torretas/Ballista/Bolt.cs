using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bolt : MonoBehaviour
{
    Rigidbody rb;
    [HideInInspector] public Transform target;
    [HideInInspector] public float projectileVelocity;
    [HideInInspector] public int damage;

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
    public void Initialize(Transform _target, float _projectileVelocity, int _damage)
    {
        target = _target;
        projectileVelocity = _projectileVelocity;
        damage = _damage;
    }
    private void OnTriggerEnter(Collider other)
    {
        other.TryGetComponent<EnemyHealth>(out EnemyHealth enemigo);
        if(enemigo != null)
        {
            enemigo.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
