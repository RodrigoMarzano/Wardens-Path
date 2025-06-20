using UnityEngine;

public class Rock : Projectile
{
    private void OnTriggerEnter(Collider other)
    {
        other.TryGetComponent<EnemyHealth>(out EnemyHealth enemy);
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }
    }
}