using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VillageWallsHealth : MonoBehaviour
{
    [SerializeField] private float health;
    [SerializeField] private GameObject defeatMenu;
    private void Awake()
    {
        defeatMenu.SetActive(false);
    }
    private void LoseHealth(float dmg)
    {
        health -= dmg;
        EnemySpawner.instance.onEnemyDestroy?.Invoke();
        if (health <= 0)
        {
            health = 0;
            defeatMenu.SetActive(true);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<EnemyHealth>(out EnemyHealth eh))
        {
            LoseHealth(eh.damage);
            Destroy(eh.gameObject);
        }
    }
}
