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
    private GameObject buildingInstance;
    private MeshRenderer meshRenderer;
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
        {
            meshRenderer.material.color = selectedColor;
        }
        else if (isHovering || isForcedHover)
        {
            meshRenderer.material.color = hoverColor;
        }
        else
        {
            meshRenderer.material.color = defaultColor;
        }
    }
    public void PlaceBuilding(GameObject turretPrefab)
    {
        if (isOccupied || turretPrefab == null) return;

        Turrets turret = turretPrefab.GetComponent<Turrets>();
        if (turret == null) return;

        Vector3 placementPos = transform.position + buildingOffset;
        if (turret.TryBuild(placementPos))
        {
            isOccupied = true;
        }
    }
    public void DestroyBuilding()
    {
        Destroy(buildingInstance);
        isOccupied = false;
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