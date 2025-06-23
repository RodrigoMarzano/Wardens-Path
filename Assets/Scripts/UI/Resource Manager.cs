using UnityEngine;
using UnityEngine.Rendering;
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
    private float gold = 500;
    private float wood = 500;
    private float stone = 500;
    private float Gold { get => gold; 
        set 
        {
            gold = Mathf.Round(value);
        } 
    }
    private float Wood { get => wood; 
        set 
        {
            wood = Mathf.Round(value);
        } 
    }
    private float Stone { get => stone; 
        set 
        {
            stone = Mathf.Round(value);
        } 
    }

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
        goldText.text = $"{Gold}";
        woodText.text = $"{Wood}";
        stoneText.text = $"{Stone}";
        animation.GetComponent<AnimatedText>().Animate();
    }
    private void UpdateUI()
    {
        goldText.text = $"{Gold}";
        woodText.text = $"{Wood}";
        stoneText.text = $"{Stone}";
    }

    public void AddGold(float amount)
    {
        Gold += amount;
        UpdateUI(goldText);
    }
    public void AddWood(float amount, ResourceTile rt)
    {
        int s = Stamina;
        Stamina -= woodStaminaCost;
        if (noStamina)
        {
            Stamina = s;
            return;
        }
        Wood += amount;
        rt.currentHealth -= woodDamage;
        UpdateUI(woodText);
    }
    public void AddStone(float amount, ResourceTile rt)
    {
        int s = Stamina;
        Stamina -= stoneStaminaCost;
        if (noStamina)
        {
            Stamina = s;
            return;
        }
        Stone += amount;
        rt.currentHealth -= stoneDamage;
        UpdateUI(stoneText);
    }
    public void ResetStamina ()
    {
        Stamina = maxStamina;
    }
    public bool TrySpendGold(float amount)
    {
        if (amount > Gold)
            return false;
        Gold -= amount;
        UpdateUI(goldText);
        return true;
    }
    public bool TrySpendWood(float amount)
    {
        if (amount > Wood)
            return false;
        Wood -= amount;
        UpdateUI(woodText);
        return true;
    }
    public bool TrySpendStone(float amount)
    {
        if (amount > Stone)
            return false;
        Stone -= amount;
        UpdateUI(stoneText);
        return true;
    }
}