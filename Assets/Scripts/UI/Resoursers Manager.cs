using UnityEngine;
using UnityEngine.UI;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;

    [Header("References")]
    public Text goldText;
    public Text woodText;
    public Text stoneText;
    public Slider woodStaminaSlider;
    public Slider stoneStaminaSlider;

    [Header("Attributes")]
    public int maxStamina = 100;
    public int woodStaminaCost = 10;
    public int stoneStaminaCost = 10;
    public int woodDamage = 5;
    public int stoneDamage = 5;

    [HideInInspector] public int Stamina
    {
        get => stamina;
        set
        {
            stamina = value;
            if (stamina < 0)
            {
                stamina = 0;
                noStamina = true;
            }
        }
    }
    [HideInInspector] public bool noStamina = false;
    private int stamina = 100;
    private int gold = 0;
    private int wood = 0;
    private int stone = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        maxStamina = Stamina;
        UpdateUI();
    }
    
    public void UpdateUI()
    {
        goldText.text = $"{gold}";
        woodText.text = $"{wood}";
        stoneText.text = $"{stone}";
    }
    
    public void AddGold(int amount)
    {
        gold += amount;
        UpdateUI();
    }
    public void AddWood(int amount, ResourceTile rt)
    {
        int s = Stamina;
        Stamina -= woodStaminaCost;
        if (noStamina)
        {
            Stamina = s;
            return;
        }
        wood += amount;
        rt.currentHealth -= woodDamage;
        UpdateUI();
    }
    public void AddStone(int amount, ResourceTile rt)
    {
        int s = Stamina;
        Stamina -= stoneStaminaCost;
        if (noStamina)
        {
            Stamina = s;
            return;
        }
        stone += amount;
        rt.currentHealth -= stoneDamage;
        UpdateUI();
    }

    public void ResetStamina ()
    {
        Stamina = maxStamina;
        UpdateUI();
    }
}