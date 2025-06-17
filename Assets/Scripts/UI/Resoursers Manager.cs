using UnityEngine;
using UnityEngine.UI;

public class ResourceManager : MonoBehaviour
{
    public int gold = 100;
    public int wood = 50;
    public int stone = 75;

    public Text goldText;
    public Text woodText;
    public Text stoneText;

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

    public void AddResources(int g, int w, int s)
    {
        gold += g;
        wood += w;
        stone += s;
        UpdateUI();
    }
}