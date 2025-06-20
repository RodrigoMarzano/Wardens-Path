using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonBall : Projectile
{
    private int cont = 0;
    private void OnTriggerEnter(Collider other)
    {
        if (cont <= 3)
        {
            other.TryGetComponent<EnemyHealth>(out EnemyHealth enemy);
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                cont++;
            }
        }
        else Destroy(gameObject);
    }
}