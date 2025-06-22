using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    public int coinsDropped = 5;
    [SerializeField] private float health;
    public int damage = 1;

    [HideInInspector] public List<Turrets> turrets;
    private UnityEvent onDeath = new();
    private void Start()
    {
        onDeath.AddListener(Death);
    }
    public void TakeDamage(float dmg)
    {
        health -= dmg;
        if (health <= 0)
            onDeath?.Invoke();
    }
    private void Death()
    {
        turrets.ForEach(turret => turret.enemyDeath?.Invoke(transform));
        EnemySpawner.instance.onEnemyDestroy?.Invoke();
        ResourceManager.Instance.AddGold(coinsDropped);
        Destroy(gameObject);
    }
}