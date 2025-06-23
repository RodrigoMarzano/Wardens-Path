using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretTile : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private Color hoverColor;
    [SerializeField] private Color selectedColor;

    [HideInInspector] public bool isOccupied = false;
    [HideInInspector] public bool isHovering = false;
    [HideInInspector] public bool isSelected = false;
    [HideInInspector] public bool isForcedHover = false;
    [HideInInspector] public bool isUp = false;
    private Vector3 buildingOffset = Vector3.up * 0.25f;
    private MeshRenderer meshRenderer;
    private Turrets turret;
    private Color defaultColor;

    private void Start()
    {
        if (meshRenderer == null)
            meshRenderer = GetComponent<MeshRenderer>();
        defaultColor = meshRenderer.material.color;
    }
    private void Update()
    {
        HoverHandler();
        isHovering = false;
    }
    private void HoverHandler()
    {
        if (isSelected)
            meshRenderer.material.color = selectedColor;
        else if (isHovering || isForcedHover)
            meshRenderer.material.color = hoverColor;
        else
            meshRenderer.material.color = defaultColor;
    }
    public void PlaceBuilding(GameObject turretPrefab)
    {
        if (isOccupied || turretPrefab == null) return;

        Turrets t = turretPrefab.GetComponent<Turrets>();
        if (t == null) return;

        Vector3 placementPos = transform.position + buildingOffset;
        turret = t.TryBuild(placementPos);
        if (turret != null)
            isOccupied = true;
    }
    public void DestroyBuilding()
    {
        ResourceManager.Instance.AddGold(turret.GoldSpent * .8f);
        Destroy(turret.gameObject);
        isOccupied = false;
    }
    public float ReturnUpgradePrice()
    {
        return turret.UpgradePrice;
    }
    public void Upgrade()
    {
        turret.Upgrade();
    }
    public void LockVisual()
    {
        transform.localScale = new Vector3(0.87f, 0.87f, 0.87f);
        isOccupied = true;
        isUp = false;
    }

    public void UnlockVisual()
    {
        transform.localScale = new Vector3(0.87f, 1.6f, 0.87f);
        isOccupied = false;
        isHovering = false;
        isForcedHover = false;
        isUp = true;
    }

}