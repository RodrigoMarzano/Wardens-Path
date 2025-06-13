using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

public class MouseInputHandler : MonoBehaviour
{
    [SerializeField] private LayerMask terrenoElevado;
    [SerializeField] private LayerMask estructuras;
    [SerializeField] private LayerMask UILayer;
    [SerializeField] private GameObject canvas;
    
    private Camera cam;
    private GameObject clickedObject;
    private List<GameObject> menues = new();
    private void Start()
    {
        cam = GameObject.Find("Camera").GetComponent<Camera>();
        foreach (Transform t in canvas.transform)
            menues.Add(t.gameObject);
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
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, terrenoElevado))
            {
                clickedObject = hit.collider.gameObject;
                if (clickedObject.TryGetComponent<HexTile>(out HexTile cell))
                {
                    BuildMenu.instance.OpenMenu(cell);
                }
            }
            else if (Physics.Raycast(ray, out RaycastHit hit2, Mathf.Infinity, estructuras))
            {
                clickedObject = hit2.collider.gameObject;
                if (clickedObject.TryGetComponent<DayNight>(out DayNight dn))
                {
                    dn.selecionado = true;
                }
            }
            else if (clickedObject != null)
                menues.Where(m => m.activeSelf).ToList().ForEach(m => m.SetActive(false));    
        }
    }
    private void MouseHover()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, terrenoElevado))
        {
            GameObject hovered = hit.collider.gameObject;
            if (hovered.TryGetComponent<HexTile>(out HexTile tile))
                tile.isHovering = true;
        }
    }
}
