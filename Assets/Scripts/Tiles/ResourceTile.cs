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

    private int currentState = 0;
    public float maxHealth = 100f;
    private float currentHealth;
    private bool isBroken = false;
    private int totalClicks = 20;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void SetState(int index)
    {
        if (index < 0 || index >= tileStates.Count) return;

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
}