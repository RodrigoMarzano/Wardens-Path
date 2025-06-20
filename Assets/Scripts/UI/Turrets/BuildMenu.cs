using UnityEngine;

public class BuildMenu : MonoBehaviour
{
    public static BuildMenu instance;
    public GameObject menuUI;   
    private TurretTile selectedTile; 

    [Header("Buildings Prefabs")]
    public GameObject crossbowPrefab;
    public GameObject catapultPrefab;
    public GameObject cannonPrefab;
    


    private void Awake()
    {
        instance = this; 
        menuUI.SetActive(false); 
    }

    public void OpenMenu(TurretTile tile)
    {
        if (selectedTile != null)
            selectedTile.isSelected = false; 

        selectedTile = tile;
        selectedTile.isSelected = true; 
        menuUI.SetActive(true);
    }


    public void CloseMenu()
    {
        if (selectedTile != null)
            selectedTile.isSelected = false;

        menuUI.SetActive(false);
    }


    public void DestroyBuilding()
    {
        selectedTile.DestroyBuilding();
        CloseMenu();
    }
    public void BuildCrossbow()
    {
        selectedTile.PlaceBuilding(crossbowPrefab);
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