using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;

public class Carpenter : MonoBehaviour
{
    [SerializeField] private GameObject carpenterUI;
    private List<TurretTile> lockedParcels;
    private TurretTile selectedLockedTile = null;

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
    private void Update()
    {
        lockedParcels.Where(lp => lp.isSelected && lp.isUp).ToList().ForEach(lp => CloseMenu());
    }

    public void OpenMenu()
    {
        carpenterUI.SetActive(true);

        foreach (var parcel in lockedParcels)
        {
            if (parcel != null && !parcel.isUp)  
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
    }
}