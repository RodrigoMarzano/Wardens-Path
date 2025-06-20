using System.Collections.Generic;
using UnityEngine;

public class Carpenter : MonoBehaviour
{
    [SerializeField] private GameObject carpenterUI;
    [SerializeField] private List<TurretTile> lockedParcels;

    private void Start()
    {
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
        if (ResourceManager.Instance.TrySpendWood(40))
        {
            foreach (var parcel in lockedParcels)
            {
                if (parcel != null)
                    parcel.UnlockVisual();
            }

            CloseMenu();
        }
        else
        {
            Debug.Log("No tenés suficiente madera.");
        }
    }
}