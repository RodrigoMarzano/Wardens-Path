using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.WSA;

public class MouseInputHandler : MonoBehaviour
{
    [SerializeField] private LayerMask highGround;
    [SerializeField] private LayerMask buildings;
    [SerializeField] private LayerMask resources;
    [SerializeField] private GameObject canvas;

    private TurretTile tile = null;
    private Camera cam;
    private Carpenter carpenter;
    private GameObject clickedObject;
    private List<GameObject> menus = new();
    private void Start()
    {
        carpenter = GetComponent<Carpenter>();
        cam = GameObject.Find("Camera").GetComponent<Camera>();
        foreach (Transform t in canvas.transform)
            menus.Add(t.gameObject);
    }
    void Update()
    {
        MouseHover();
        MouseClick();
    }
    private void MouseClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current.IsPointerOverGameObject())
                return;
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, highGround))
            {
                clickedObject = hit.collider.gameObject;
                if (clickedObject.TryGetComponent<TurretTile>(out TurretTile cell))
                    BuildMenu.instance.OpenMenu(cell);
            }
            else if (Physics.Raycast(ray, out RaycastHit hit2, Mathf.Infinity, buildings))
            {
                clickedObject = hit2.collider.gameObject;
                if (clickedObject.CompareTag("Carpenter"))
                    carpenter.OpenMenu();
                if (clickedObject.CompareTag("Save Point"))
                    menus.FirstOrDefault(m => m.name == "DayNight").SetActive(true);
                if (clickedObject.CompareTag("Blacksmith"))
                    menus.FirstOrDefault(m => m.name == "Blacksmith").SetActive(true);
            }
            else if (Physics.Raycast(ray, out RaycastHit hit3, Mathf.Infinity, resources))
            {
                clickedObject = hit3.collider.gameObject;
                if (clickedObject.TryGetComponent<ResourceTile>(out ResourceTile rt))
                    rt.TakeDamage();
            }
            else if (Physics.Raycast(ray, out RaycastHit hit4, Mathf.Infinity))
            {
                clickedObject = hit4.collider.gameObject;
                if (clickedObject.TryGetComponent<Carpenter>(out Carpenter carpenter))
                    carpenter.OpenMenu();
            }
            else if (clickedObject != null)
                menus.Where(m => m.activeSelf).ToList().ForEach(m => m.SetActive(false));
        }
    }
    private void MouseHover()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, highGround))
        {
            GameObject hovered = hit.collider.gameObject;
            if (hovered.TryGetComponent<TurretTile>(out TurretTile tile))
            {
                this.tile = tile;
                switch (tile.CurrentState)
                {
                    case TileState.Unlocked:
                        if (!GameState.isFreeCameraActive)
                            tile.SetState(TileState.Hovering);
                        break;
                    case TileState.Purchasable:
                        tile.SetState(TileState.HoveringPurchase);
                        break;
                    default:
                        break;
                }
            }
        }
        else if (tile != null)
            switch (tile.CurrentState)
            {
                case TileState.Hovering:
                    tile.SetState(TileState.Unlocked);
                    break;
                case TileState.HoveringPurchase:
                    tile.SetState(TileState.Purchasable);
                    break;
                default:
                    break;
            }
    }
}
