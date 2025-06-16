using UnityEngine;

public class BuildMenu : MonoBehaviour
{
    public static BuildMenu instance;
    public GameObject menuUI;   
    private TurretTile selectedTile; // Guarda el tile donde se instanciará el edificio

    [Header("Buildings Prefabs")]
    public GameObject crossbowPrefab;
    public GameObject catapultPrefab;
    public GameObject cannonPrefab;

    private void Awake()
    {
        instance = this; // Singleton para acceder desde `Tile.cs`
        menuUI.SetActive(false); // Oculta el menú al inicio
    }

    public void OpenMenu(TurretTile tile)
    {
        selectedTile = tile;
        menuUI.SetActive(true); // Muestra el menú
    }

    public void CloseMenu()
    {
        menuUI.SetActive(false); // Oculta el menú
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
}