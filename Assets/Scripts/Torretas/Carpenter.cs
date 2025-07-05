using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;

public class Carpenter : MonoBehaviour
{
    [SerializeField] private GameObject carpenterUI;
    private List<TurretTile> lockedParcels;
    private void Start()
    {
        GameObject scafolding = GameObject.Find("TurretTiles");
        lockedParcels = new List<TurretTile>(scafolding.GetComponentsInChildren<TurretTile>());
    }

    public void OpenMenu()
    {
        GameState.canPlayerMove = false;
        GameState.isFreeCameraActive = true;

        carpenterUI.SetActive(true);

        foreach (var parcel in lockedParcels)
        {
            if (parcel != null && !parcel.isUp)
            {
                parcel.onColorChange.Invoke(ColorState.Hovering);
                parcel.isForcedHover = true;
            }
        }
    }


    public void CloseMenu()
    {
        GameState.canPlayerMove = true;
        GameState.isFreeCameraActive = false;

        carpenterUI.SetActive(false);

        foreach (var parcel in lockedParcels)
        {
            if (parcel != null)
            {
                parcel.onColorChange.Invoke(ColorState.Default);
                parcel.isSelected = true;
            }
        }
    }

    public void UnlockParcels()
    {
        TurretTile selectedTile = BuildMenu.instance.selectedTile;
        if (!lockedParcels.Contains(selectedTile))
            return;
        if (ResourceManager.Instance.TrySpendWood(40))
        {
            selectedTile.UnlockVisual(); 
            selectedTile.isSelected = true;
            CloseMenu();
        }
    }
}