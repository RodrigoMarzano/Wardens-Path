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
        float price = selectedTile.Turret.UpgradePrice;
        upgradeGold.text = $"{price}";
    }
    public void OpenMenu(TurretTile tile)
    {
        if (selectedTile != null) 
            switch (selectedTile.CurrentState)
            {
                case TileState.Selected:
                    selectedTile.SetState(TileState.Unlocked);
                    break;
                case TileState.SelectedPurchase:
                    selectedTile.SetState(TileState.Purchasable);
                    break;
                default:
                    break;
            }
        selectedTile = tile;
        if (tile.CurrentState == TileState.Hovering)
        {
            if (selectedTile.IsOccupied)
            {
                UpdateUpgradePrice();
                upgradeMenu.SetActive(true);
            }
            else
                buyMenu.SetActive(true);
        }
        switch (tile.CurrentState)
        {
            case TileState.Hovering:
                tile.SetState(TileState.Selected);
                break;
            case TileState.HoveringPurchase:
                tile.SetState(TileState.SelectedPurchase);
                break;
            default:
                break;
        }
    }
    public void CloseMenu()
    {
        if (selectedTile != null)
            selectedTile.SetState(TileState.Unlocked);
        upgradeMenu.SetActive(false);
        buyMenu.SetActive(false);
    }
    public void Upgrade()
    {
        selectedTile.Turret.Upgrade();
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