using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VillageWallsHealth : MonoBehaviour
{

    [SerializeField] private float vida;
    [SerializeField] private GameObject defeatMenu;

    private void Awake()
    {
        defeatMenu.SetActive(false);
    }
    public void LoseHealth(float dmg)
    {
        vida -= dmg;
        EnemySpawner.instance.onEnemyDestroy?.Invoke();
        if (vida <= 0)
        {
            vida = 0;
            defeatMenu.SetActive(true);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<EnemyHealth>(out EnemyHealth eh))
            LoseHealth(eh.damage);
    }
}
