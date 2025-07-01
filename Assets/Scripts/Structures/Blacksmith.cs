using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Blacksmith : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Text ballistaText;
    [SerializeField] private Text catapultText;
    [SerializeField] private Text cannonText;
    [SerializeField] private GameObject blacksmithMenu;

    [Header("Attributes")]
    [SerializeField] private float ballistaUpgradeCost;
    [SerializeField] private float catapultUpgradeCost;
    [SerializeField] private float cannonUpgradeCost;

    [HideInInspector] public List<Turrets> turrets;
    [HideInInspector] public static Blacksmith instance;

    public int BallistaLevel { get; private set; } = 0;
    public int CatapultLevel { get; private set; } = 0;
    public int CannonLevel { get; private set; } = 0;

    private void Awake()
    {
        instance = this;
        turrets = new List<Turrets>();
    }
    private void Start()
    {
        ballistaText.text = $"{ballistaUpgradeCost}";
        catapultText.text = $"{catapultUpgradeCost}";
        cannonText.text = $"{cannonUpgradeCost}";
    }
    public void CloseMenu()
    {
        blacksmithMenu.SetActive(false);
    }
    public void UpgradeBallista()
    {
        if (!ResourceManager.Instance.TrySpendStone(ballistaUpgradeCost))
            return;
        BallistaLevel++;
        turrets.Where(t => t is Ballista).ToList().ForEach(t => t.levelCap = BallistaLevel);
        ballistaUpgradeCost *= 1.7f;
        ballistaText.text = $"{ballistaUpgradeCost}";
    }
    public void UpgradeCatapult()
    {
        if (!ResourceManager.Instance.TrySpendStone(catapultUpgradeCost))
            return;
        CatapultLevel++;
        turrets.Where(t => t is Catapult).ToList().ForEach(t => t.levelCap = CatapultLevel);
        catapultUpgradeCost *= 1.7f;
        catapultText.text = $"{catapultUpgradeCost}";
    }
    public void UpgradeCannon()
    {
        if (!ResourceManager.Instance.TrySpendStone(cannonUpgradeCost))
            return;
        CannonLevel++;
        turrets.Where(t => t is Cannon).ToList().ForEach(t => t.levelCap = CannonLevel);
        cannonUpgradeCost *= 1.7f;
        cannonText.text = $"{cannonUpgradeCost}";
    }
}
