using UnityEngine;
using UnityEngine.Tilemaps;

public class TileSelector : MonoBehaviour
{
    public LayerMask terrenoElevado;
    public GameObject a;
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
                    cell.PlaceBuilding(a);
                }
            }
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
