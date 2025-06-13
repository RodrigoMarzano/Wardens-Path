using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonBall : MonoBehaviour
{
    [SerializeField] private float projectileLifeTime = 5f;
    [SerializeField] private int damage = 10;

    private void Start()
    {
        Destroy(gameObject, projectileLifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        other.TryGetComponent<EnemyHealth>(out EnemyHealth enemy);
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }
    }
}