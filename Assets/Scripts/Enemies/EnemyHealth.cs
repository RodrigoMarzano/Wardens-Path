using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public int coinsDropped = 5;

    [Header("Vida")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("Visual del Corazón")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private Image heartUI;
    [SerializeField] private Sprite[] heartStages;

    private Camera cam;

    public int damage = 1;

    [HideInInspector] public List<Turrets> turrets;
    private UnityEvent onDeath = new();

    private void Start()
    {
        currentHealth = maxHealth;
        onDeath.AddListener(Death);
        UpdateHeartVisual();
        cam = GameObject.Find("Camera").GetComponent<Camera>();
        canvas.transform.LookAt(
            cam.transform.position,
            cam.transform.up
        );
    }

    private void Update()
    {
        if (canvas != null)
        {
            canvas.transform.LookAt(
                cam.transform.position,
                cam.transform.up
            );
        }
    }

    public void TakeDamage(float dmg)
    {
        currentHealth = Mathf.Max(currentHealth - dmg, 0f);
        UpdateHeartVisual();

        if (currentHealth <= 0f)
            onDeath?.Invoke();
    }

    private void UpdateHeartVisual()
    {
        if (heartUI == null || heartStages == null || heartStages.Length == 0)
        {
            return;
        }
        float healthPercent = currentHealth / maxHealth;
        int index = Mathf.Clamp(
            Mathf.FloorToInt(healthPercent * heartStages.Length),
            0,
            heartStages.Length - 1
        );
        heartUI.sprite = heartStages[index];
    }

    private void Death()
    {
        turrets.ForEach(turret => turret.enemyDeath?.Invoke(transform));
        EnemySpawner.instance.onEnemyDestroy?.Invoke();
        ResourceManager.Instance.AddGold(coinsDropped);
        Destroy(gameObject);
    }
}   