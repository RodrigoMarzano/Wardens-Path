using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TurretTile : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private Color hoverColor;
    [SerializeField] private Color selectedColor;
    [SerializeField] private Color purchasableColor;
    [SerializeField] private bool startUnlocked = false;
    
    public bool StartUnlocked => startUnlocked;
    [HideInInspector] public TileState CurrentState { get; private set; } = TileState.Locked;
    [HideInInspector] public Turrets Turret { get; private set; }
    [HideInInspector] public bool IsOccupied { get; private set; } = false;

    private Vector3 buildingOffset = Vector3.up * 0.25f;
    private MeshRenderer meshRenderer;
    private Color defaultColor;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        defaultColor = meshRenderer.material.color;
        if (StartUnlocked)
            UnlockTile();
    }
    private void ChangeColor(TileState state)
    {
        switch (state)
        {
            case TileState.Unlocked:
                meshRenderer.material.color = defaultColor;
                break;
            case TileState.Hovering:
                meshRenderer.material.color = hoverColor;
                break;
            case TileState.Selected:
                meshRenderer.material.color = selectedColor;
                break;
            case TileState.Purchasable:
                meshRenderer.material.color = purchasableColor;
                break;
            case TileState.HoveringPurchase:
                meshRenderer.material.color = hoverColor;
                break;
            case TileState.SelectedPurchase:
                meshRenderer.material.color = selectedColor;
                break;
            case TileState.Locked:
                meshRenderer.material.color = defaultColor;
                break;
        }
    }
    public void SetState(TileState newState)
    {
        if (CurrentState == newState) return;
        CurrentState = newState;
        ChangeColor(newState);
    }
    public void PlaceBuilding(GameObject turretPrefab)
    {
        if (IsOccupied || turretPrefab == null) return;

        Turrets t = turretPrefab.GetComponent<Turrets>();
        if (t == null) return;

        Vector3 placementPos = transform.position + buildingOffset;
        Turret = t.TryBuild(placementPos);
        if (Turret != null)
            IsOccupied = true;
    }
    public void DestroyBuilding()
    {
        ResourceManager.Instance.AddGold(Turret.GoldSpent * .8f);
        Destroy(Turret.gameObject);
        IsOccupied = false;
    }
    public void UnlockTile()
    {
        transform.localScale = new Vector3(0.87f, 1.6f, 0.87f);
        SetState(TileState.Unlocked);
    }
}
public enum TileState
{
    Unlocked,
    Hovering,
    Selected,
    Purchasable,
    HoveringPurchase,
    SelectedPurchase,
    Locked
}