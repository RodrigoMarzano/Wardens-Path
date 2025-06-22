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

    [Header("Attributes")]
    [SerializeField] private float ballistaUpgradeCost;
    [SerializeField] private float catapultUpgradeCost;
    [SerializeField] private float cannonUpgradeCost;

    [HideInInspector] public List<Turrets> turrets;
    [HideInInspector] public static Blacksmith instance;

    private int ballistaLevel = 0;
    private int catapultLevel= 0;
    private int cannonLevel = 0;

    public int BallistaLevel => ballistaLevel;
    public int CatapultLevel => catapultLevel;
    public int CannonLevel => cannonLevel;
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
        GameObject clicked = EventSystem.current.currentSelectedGameObject;
        Transform canvas = clicked.transform.parent;
        canvas.gameObject.SetActive(false);
    }
    public void UpgradeBallista()
    {
        if (ResourceManager.Instance.CompareStone(ballistaUpgradeCost))
            return;
        ballistaLevel++;
        turrets.Where(t => t is Ballista).ToList().ForEach(t => t.upgradeLevel = ballistaLevel);
        ballistaUpgradeCost *= 1.7f;
        ballistaText.text = $"{ballistaUpgradeCost}";
    }
    public void UpgradeCatapult()
    {
        if (ResourceManager.Instance.CompareStone(catapultUpgradeCost))
            return;
        catapultLevel++;
        turrets.Where(t => t is Catapult).ToList().ForEach(t => t.upgradeLevel = catapultLevel);
        catapultUpgradeCost *= 1.7f;
        catapultText.text = $"{catapultUpgradeCost}";
    }
    public void UpgradeCannon()
    {
        if (!ResourceManager.Instance.CompareStone(cannonUpgradeCost))
            return;
        cannonLevel++;
        turrets.Where(t => t is Cannon).ToList().ForEach(t => t.upgradeLevel = cannonLevel);
        cannonUpgradeCost *= 1.7f;
        cannonText.text = $"{cannonUpgradeCost}";
    }
}
