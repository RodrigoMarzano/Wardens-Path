using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    public int coinsDropped = 5;
    [SerializeField] private int health;

    private UnityEvent onDeath = new();

    private void Start()
    {
        onDeath.AddListener(Death);
    }
    public void TakeDamage(int dmg)
    {
        health -= dmg;
        if (health <= 0) 
            onDeath?.Invoke();
    }
    private void Death()
    {
        EnemySpawner.instance.onEnemyDestroy?.Invoke();
        ResourceManager.Instance.AddResources(coinsDropped, 0, 0);
        

        Destroy(gameObject);
    }
}