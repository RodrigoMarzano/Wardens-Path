using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class BuildMenu : MonoBehaviour
{
    [Header("Menues")]
    [SerializeField] private GameObject buyMenu;   
    [SerializeField] private GameObject upgradeMenu;   
    [SerializeField] private Text upgradeGold;

    [Header("Building Prefabs")]
    [SerializeField] private GameObject ballistaPrefab;
    [SerializeField] private GameObject catapultPrefab;
    [SerializeField] private GameObject cannonPrefab;

    [HideInInspector] public static BuildMenu instance;
    [HideInInspector] public TurretTile selectedTile; 

    private UnityEvent onUpgradeMenu = new();
    private void Awake()
    {
        instance = this; 
        buyMenu.SetActive(false); 
    }
    private void Start()
    {
        onUpgradeMenu.AddListener(UpdateUpgradePrice);
    }
    private void UpdateUpgradePrice()
    {
        float price = selectedTile.ReturnUpgradePrice();
        upgradeGold.text = $"{price}";
    }
    public void OpenMenu(TurretTile tile)
    {
        if (selectedTile != null)
            selectedTile.onColorChange.Invoke(ColorState.Default);
        selectedTile = tile;
        selectedTile.isSelected = true;
        selectedTile.onColorChange.Invoke(ColorState.Selected);
        if (!tile.isUp)
            return;
        if (selectedTile.isOccupied)
        {
            UpdateUpgradePrice();
            upgradeMenu.SetActive(true);
        }
        else
            buyMenu.SetActive(true);
    }

    public void CloseMenu()
    {
        if (selectedTile != null)
        {
            selectedTile.onColorChange.Invoke(ColorState.Default);
            selectedTile.isSelected = false;
        }
        upgradeMenu.SetActive(false);
        buyMenu.SetActive(false);
    }

    public void Upgrade()
    {
        selectedTile.Upgrade();
        UpdateUpgradePrice();
    }
    public void DestroyBuilding()
    {
        selectedTile.DestroyBuilding();
        CloseMenu();
    }
    public void BuildBallista()
    {
        selectedTile.PlaceBuilding(ballistaPrefab);
        CloseMenu();
    } 

    public void BuildCatapult()
    {
        selectedTile.PlaceBuilding(catapultPrefab);
        CloseMenu();
    }

    public void BuildCannon()
    {
        selectedTile.PlaceBuilding(cannonPrefab);
        CloseMenu();
    }
    public void CloseMenuExternally()
    {
        CloseMenu();
    }

}