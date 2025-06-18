using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResourceTile : MonoBehaviour
{
    [System.Serializable]
    public class TileState
    {
        public string name;
        public Mesh mesh;
        public MeshCollider meshCollider;
    }

    public MeshFilter meshFilter;
    public MeshCollider meshCollider;
    public List<TileState> tileStates;
    public Slider healthBar;


    public int woodAmount = 0;
    public int stoneAmount = 0;
    public float maxWoodStamina = 100f;
    public float maxStoneStamina = 100f;
    private float currentWoodStamina;
    private float currentStoneStamina;

    private int currentState = 0;
    public float maxHealth = 100f;
    private float currentHealth;
    private bool isBroken = false;


    void Start()
    {
        currentHealth = maxHealth;
        currentWoodStamina = maxWoodStamina;
        currentStoneStamina = maxStoneStamina;
        UpdateHealthBar();
        UpdateStaminaUI();
    }

    void UpdateStaminaUI()
    {
        ResourceManager.Instance.UpdateStaminaUI(currentWoodStamina, maxWoodStamina, currentStoneStamina, maxStoneStamina);
    }



    public void SetState(int index)
    {
        if (index < 0 || index >= tileStates.Count) return;


        if (gameObject.CompareTag("Wood") && currentWoodStamina <= 0)
        {
            Debug.Log("No hay suficiente estamina para cambiar el tile de madera.");
            return;
        }
        else if (gameObject.CompareTag("Stone") && currentStoneStamina <= 0)
        {
            Debug.Log("No hay suficiente estamina para cambiar el tile de piedra.");
            return;
        }

        currentState = index;
        meshFilter.mesh = tileStates[index].mesh;
        meshCollider.sharedMesh = tileStates[index].mesh;
    }

    public int GetCurrentState() => currentState;

    void OnMouseDown()
    {
        TakeDamage(5f);
    }

    public void TakeDamage(float damage)
    {
        if (isBroken) return;

        // Verificar estamina antes de aplicar daño
        if (gameObject.CompareTag("Wood") && currentWoodStamina <= 0)
        {
            Debug.Log("⚠ No hay suficiente estamina para recolectar madera.");
            return;
        }
        else if (gameObject.CompareTag("Stone") && currentStoneStamina <= 0)
        {
            Debug.Log("⚠ No hay suficiente estamina para recolectar piedra.");
            return;
        }

        CollectResource(); // Solo recolecta si hay estamina

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();

        int newState = Mathf.RoundToInt(((maxHealth - currentHealth) / maxHealth) * (tileStates.Count - 1));
        SetState(newState);

        if (currentHealth <= 0)
        {
            MakeTileUseless();
        }
    }


    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.value = currentHealth / maxHealth;
        }
    }

    void MakeTileUseless()
    {
        Debug.Log("El tile ya no sirve.");
        isBroken = true;
        SetState(tileStates.Count - 1);
    }
    void CollectResource()
    {
        if (isBroken) return;

        if (gameObject.CompareTag("Wood"))
        {
            if (currentWoodStamina > 0)
            {
                ResourceManager.Instance.AddResources(0, 10, 0);
                ResourceManager.Instance.UpdateStaminaUI(currentWoodStamina, maxWoodStamina, currentStoneStamina, maxStoneStamina);
                currentWoodStamina -= 10f;
                Debug.Log($"Madera recolectada. Estamina restante: {currentWoodStamina}/{maxWoodStamina}");
            }
            else
            {
                Debug.Log("⚠ Estamina de madera agotada.");
            }
        }
        else if (gameObject.CompareTag("Stone"))
        {
            if (currentStoneStamina > 0)
            {
                ResourceManager.Instance.AddResources(0, 0, 10);
                ResourceManager.Instance.UpdateStaminaUI(currentWoodStamina, maxWoodStamina, currentStoneStamina, maxStoneStamina);

                currentStoneStamina -= 10f;
                Debug.Log($"Piedra recolectada. Estamina restante: {currentStoneStamina}/{maxStoneStamina}");
            }
            else
            {
                Debug.Log("⚠ Estamina de piedra agotada.");
            }
        }
    }

    public void RestoreStamina()
    {
        currentWoodStamina = maxWoodStamina;
        currentStoneStamina = maxStoneStamina;
        UpdateStaminaUI();
    }
}
