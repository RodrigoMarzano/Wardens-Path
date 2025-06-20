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
        healthBar.gameObject.SetActive(false);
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
        if (rm.noStamina) return;

        currentHealth -= 10;
        currentHealth = Mathf.Max(currentHealth, 0); 

        UpdateHealthBar();

        int newState;
        float healthRatio = currentHealth / maxHealth;

        if (healthRatio > 0.75f)
            newState = 0;
        else if (healthRatio > 0.5f)
            newState = 1;
        else if (healthRatio > 0.375f)
            newState = 2;
        else if (healthRatio > 0.0f)
            newState = 3;
        else
            newState = 4; 

        SetState(newState);

        if (newState < tileStates.Count - 1)
            CollectResource();
    }
    
    void UpdateHealthBar()
    {
        if (healthBar != null)
            healthBar.value = currentHealth / maxHealth;
    }

    void CollectResource()
    {
        if (currentState >= tileStates.Count - 1)
            return;

        if (gameObject.CompareTag("Wood"))
            rm.AddWood(yieldAmmount, this);
        else if (gameObject.CompareTag("Stone"))
            rm.AddStone(yieldAmmount, this);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && healthBar != null)
            healthBar.gameObject.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && healthBar != null)
            healthBar.gameObject.SetActive(false);
    }

}
