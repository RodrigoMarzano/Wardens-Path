using UnityEngine;

public class BuildMenu : MonoBehaviour
{
    public static BuildMenu instance;
    public GameObject menuUI;   
    private HexTile selectedTile; // Guarda el tile donde se instanciará el edificio

    [Header("Prefabs de edificios")]
    public GameObject housePrefab;
    public GameObject towerPrefab;
    public GameObject factoryPrefab;

    private void Awake()
    {
        instance = this; // Singleton para acceder desde `Tile.cs`
        menuUI.SetActive(false); // Oculta el menú al inicio
    }

    public void OpenMenu(HexTile tile)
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
    public void BuildHouse()
    {
        selectedTile.PlaceBuilding(housePrefab);
        CloseMenu();
    } 

    public void BuildTower()
    {
        selectedTile.PlaceBuilding(towerPrefab);
        CloseMenu();
    }

    public void BuildFactory()
    {
        selectedTile.PlaceBuilding(factoryPrefab);
        CloseMenu();
    }
}