using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannon : MonoBehaviour
{
    public float attackRadius = 5f; // Radio de daño
    public float attackInterval = 2f; // Intervalo entre ataques
    public int damageAmount = 20; // Daño infligido
    public LayerMask enemyLayer; // Capa de los enemigos

    private void Start()
    {
        StartCoroutine(AttackArea());
    }

    IEnumerator AttackArea()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackInterval);
            DamageEnemiesInArea();
        }
    }

    void DamageEnemiesInArea()
    {
        Collider[] hitEnemies = Physics.OverlapSphere(transform.position, attackRadius, enemyLayer);

        foreach (Collider enemy in hitEnemies)
        {
            if (enemy.TryGetComponent<VidaEnemigo>(out VidaEnemigo enemyScript))
            {
                enemyScript.RecibirDaño(damageAmount);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}