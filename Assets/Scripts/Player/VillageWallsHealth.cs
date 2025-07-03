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

    [Header("Visual del Corazón")]
    [SerializeField] private Image heartUI;
    [SerializeField] private Sprite[] heartStages;

    private void Awake()
    {
        defeatMenu.SetActive(false);
        health = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = health;
        }

        UpdateHeartVisual();
    }

    private void LoseHealth(float dmg)
    {
        health -= dmg;
        health = Mathf.Max(0f, health);

        if (healthSlider != null)
            healthSlider.value = health;

        UpdateHeartVisual();

        EnemySpawner.instance.onEnemyDestroy?.Invoke();

        if (health <= 0)
        {
            defeatMenu.SetActive(true);
        }
    }

    private void UpdateHeartVisual()
    {
        if (heartUI == null || heartStages == null || heartStages.Length == 0)
            return;

        float healthPercent = health / maxHealth;
        int index = Mathf.Clamp(
            Mathf.FloorToInt(healthPercent * heartStages.Length),
            0,
            heartStages.Length - 1
        );
        heartUI.sprite = heartStages[index];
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