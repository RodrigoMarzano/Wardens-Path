using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VillageWallsHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private GameObject defeatMenu;
    private float health;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;

    private void Awake()
    {
        defeatMenu.SetActive(false);
        health = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = health;
        }
    }

    private void LoseHealth(float dmg)
    {
        health -= dmg;
        health = Mathf.Max(0f, health);

        if (healthSlider != null)
            healthSlider.value = health;

        EnemySpawner.instance.onEnemyDestroy?.Invoke();

        if (health <= 0)
        {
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