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

    [Header("Attributes")]
    [SerializeField] private int yieldAmmount = 10;
    public int maxHealth = 100;

    [Header("References")]
    public Slider healthBar;
    public List<TileState> tileStates;

    [HideInInspector] public float currentHealth;

    private MeshFilter meshFilter;
    private MeshCollider meshCollider;
    private int currentState = 0;
    private ResourceManager rm;

    void Awake()
    {
        rm = GameObject.Find("GameManager").GetComponent<ResourceManager>();
        meshFilter = GetComponent<MeshFilter>();
        meshCollider = GetComponent<MeshCollider>();
    }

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

    public void TakeDamage()
    {
        CollectResource();
        if (rm.noStamina) return;
        UpdateHealthBar();
        int newState = Mathf.RoundToInt(((maxHealth - currentHealth) / maxHealth) * (tileStates.Count - 1));
        if (currentHealth >= 0)
            SetState(newState);
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
            healthBar.value = currentHealth / maxHealth;
    }

    void CollectResource()
    {
        if (gameObject.CompareTag("Wood"))
            rm.AddWood(yieldAmmount, this);
        else if (gameObject.CompareTag("Stone"))
            rm.AddStone(yieldAmmount, this);
    }
}
