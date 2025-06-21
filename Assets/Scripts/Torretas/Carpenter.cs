using System.Collections.Generic;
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

        foreach (var parcel in lockedParcels)
        {
            if (parcel != null)
                parcel.LockVisual();
        }
    }

    public void OpenMenu()
    {
        carpenterUI.SetActive(true);

        foreach (var parcel in lockedParcels)
        {
            if (parcel != null)
                parcel.isForcedHover = true;
        }
    }

    public void CloseMenu()
    {
        carpenterUI.SetActive(false);

        foreach (var parcel in lockedParcels)
        {
            if (parcel != null)
                parcel.isForcedHover = false;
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
           CloseMenu();
        }
        else
        {
            Debug.Log("No tenés suficiente madera.");
        }
    }
}