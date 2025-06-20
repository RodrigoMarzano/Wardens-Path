using UnityEngine;
using UnityEngine.UI;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;

    [Header("References")]
    public Text goldText;
    public Text woodText;
    public Text stoneText;
    
    [Header("Attributes")]
    public int maxStamina = 100;
    public int woodStaminaCost = 10;
    public int stoneStaminaCost = 10;
    public int woodDamage = 5;
    public int stoneDamage = 5;
    public Slider staminaSlider;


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

            if (staminaSlider != null)
            {
                staminaSlider.value = stamina;
            }
        }
    }
    [HideInInspector] public bool noStamina = false;
    private int stamina = 100;
    private int gold = 100;
    private int wood = 500;
    private int stone = 500;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        maxStamina = Stamina;
        if (staminaSlider != null)
        {
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = Stamina;
        }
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
        goldText.GetComponent<AnimatedText>().Animate();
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
        woodText.GetComponent<AnimatedText>().Animate();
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
        stoneText.GetComponent<AnimatedText>().Animate();
    }

    public void ResetStamina ()
    {
        Stamina = maxStamina;
        UpdateUI();
    }

    public bool TrySpendGold(int amount)
    {
        if (gold < amount)
            return false;

        gold -= amount;
        UpdateUI();
        goldText.GetComponent<AnimatedText>().Animate(); // Opcional, pero queda lindis lindis
        return true;
    }
    public bool TrySpendWood(int amount)
    {
        if (wood < amount)
            return false;

        wood -= amount;
        UpdateUI();
        woodText.GetComponent<AnimatedText>().Animate();
        return true;
    }

}