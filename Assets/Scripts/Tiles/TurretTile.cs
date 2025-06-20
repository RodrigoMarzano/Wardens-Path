using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretTile : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private Color hoverColor;

    [SerializeField] private int turretCost = 50;
    [HideInInspector] public bool isOccupied = false; 
    [HideInInspector] public bool isHovering = false;
    [HideInInspector] public bool isSelected = false;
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
    if (isHovering || isSelected)
    {
        meshRenderer.material.color = hoverColor;
        return;
    }
    meshRenderer.material.color = defaultColor;
}
    public void PlaceBuilding(GameObject prefab)
    {
        if (prefab == null || isOccupied)
            return;

        if (ResourceManager.Instance == null)
            return;

        
        if (!ResourceManager.Instance.TrySpendGold(turretCost))
        {
            Debug.Log("No hay suficiente oro para colocar esta torreta.");
            return;
        }

        buildingInstance = Instantiate(prefab, transform.position + buildingOffset, Quaternion.identity);
        isOccupied = true;
    }
    public void DestroyBuilding()
    {
        Destroy(buildingInstance);
        isOccupied = false;
    }
}