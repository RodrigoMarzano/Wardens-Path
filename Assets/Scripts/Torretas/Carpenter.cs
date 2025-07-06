using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;

public class Carpenter : MonoBehaviour
{
    [SerializeField] private GameObject carpenterUI;
    private List<TurretTile> lockedTiles;
    private void Start()
    {
        GameObject scafolding = GameObject.Find("TurretTiles");
        lockedTiles = new List<TurretTile>(scafolding.GetComponentsInChildren<TurretTile>());
        lockedTiles = lockedTiles.Where(t => !t.StartUnlocked).ToList();
    }
    public void OpenMenu()
    {
        GameState.canPlayerMove = false;
        GameState.isFreeCameraActive = true;

        carpenterUI.SetActive(true);

        lockedTiles.Where(t => t != null && t.CurrentState == TileState.Locked).ToList()
            .ForEach(t => t.SetState(TileState.Purchasable));
    }
    public void CloseMenu()
    {
        GameState.canPlayerMove = true;
        GameState.isFreeCameraActive = false;

        carpenterUI.SetActive(false);

        lockedTiles.Where(t => t != null).ToList().ForEach(t => t.SetState(TileState.Locked));
    }
    public void UnlockTile()
    {
        TurretTile tile = BuildMenu.instance.selectedTile;
        if (!lockedTiles.Contains(tile))
            return;
        if (ResourceManager.Instance.TrySpendWood(40))
        {
            tile.UnlockTile();
            lockedTiles.Remove(tile);
            if (lockedTiles.Count == 0)
                CloseMenu();
        }
    }
}