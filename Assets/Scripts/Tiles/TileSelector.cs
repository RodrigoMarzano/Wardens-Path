using System;
using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileSelector : MonoBehaviour
{
    public LayerMask terrenoElevado;
    public LayerMask estructuras;
    Camera cam;
    private void Start()
    {
        cam = GameObject.Find("Camera").GetComponent<Camera>();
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
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, terrenoElevado))
            {
                GameObject clickedObject = hit.collider.gameObject;
                if (clickedObject.TryGetComponent<HexTile>(out HexTile cell))
                {
                    BuildMenu.instance.OpenMenu(cell);
                }
            }
            else if (Physics.Raycast(ray, out RaycastHit hit2, Mathf.Infinity, estructuras))
            {
                GameObject clickedObject = hit2.collider.gameObject;
                if (clickedObject.TryGetComponent<DayNight>(out DayNight dn))
                {
                    dn.selecionado = true;
                }
            }
        }
    }
    private Action Action { get; set; }
    public void WaitForNextClick(Action callback)
    {
        StartCoroutine(WaitForMouseClickCoroutine(callback));
    }

    private IEnumerator WaitForMouseClickCoroutine(Action callback)
    {
        yield return null;

        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

        callback?.Invoke();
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
