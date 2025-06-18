using UnityEngine;
using UnityEngine.UI;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;

    private int gold = 0;
    private int wood = 0;
    private int stone = 0;

    public Text goldText;
    public Text woodText;
    public Text stoneText;
    public Slider woodStaminaSlider;
    public Slider stoneStaminaSlider;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        goldText.text = $"{gold}";
        woodText.text = $"{wood}";
        stoneText.text = $"{stone}";
    }

    public void UpdateStaminaUI(float woodStamina, float maxWoodStamina, float stoneStamina, float maxStoneStamina)
    {
        Debug.Log($"🔍 Actualizando UI - Madera: {woodStamina}/{maxWoodStamina} - Piedra: {stoneStamina}/{maxStoneStamina}");

        if (woodStaminaSlider != null)
            woodStaminaSlider.value = woodStamina / maxWoodStamina;

        if (stoneStaminaSlider != null)
            stoneStaminaSlider.value = stoneStamina / maxStoneStamina;
    }


    public void AddResources(int g, int w, int s)
    {
        gold += g;
        wood += w;
        stone += s;
        UpdateUI();
    }
}