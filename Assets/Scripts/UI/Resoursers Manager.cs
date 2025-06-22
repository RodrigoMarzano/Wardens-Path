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
    private float gold = 100;
    private float wood = 0;
    private float stone = 500;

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


    private void UpdateUI(Text animation)
    {
        goldText.text = $"{gold}";
        woodText.text = $"{wood}";
        stoneText.text = $"{stone}";
        animation.GetComponent<AnimatedText>().Animate();
    }
    private void UpdateUI()
    {
        goldText.text = $"{gold}";
        woodText.text = $"{wood}";
        stoneText.text = $"{stone}";
    }

    public void AddGold(int amount)
    {
        gold += amount;
        UpdateUI(goldText);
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
        UpdateUI(woodText);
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
        UpdateUI(stoneText);
    }

    public void ResetStamina ()
    {
        Stamina = maxStamina;
    }

    public bool TrySpendGold(int amount)
    {
        if (gold < amount)
            return false;

        gold -= amount;
        UpdateUI(goldText);
        return true;
    }
    public bool CompareStone(float value)
    {
        if (stone > value)
        {
            stone -= value;
            UpdateUI(stoneText);
            return true;
        }
        else return false;
    }
}