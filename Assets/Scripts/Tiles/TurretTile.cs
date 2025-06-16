using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretTile : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private Color hoverColor;

    [HideInInspector] public bool isOccupied = false; // Saber si el tile ya tiene un edificio
    [HideInInspector] public bool isHovering = false;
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
        if (isHovering)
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
        buildingInstance = Instantiate(prefab, transform.position + buildingOffset, Quaternion.identity);
        isOccupied = true;
    }
    public void DestroyBuilding()
    {
        Destroy(buildingInstance);
        isOccupied = false;
    }
}