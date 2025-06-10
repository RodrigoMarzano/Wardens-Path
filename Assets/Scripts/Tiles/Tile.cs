using UnityEngine;

public class Tile : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Color hoverColor;
    private Color defaultColor;

    [Header("Building")]
    private GameObject buildingInstance;
    public bool isOccupied = false; // Saber si el tile ya tiene un edificio

    // Offset para ajustar la posición del edificio sobre el tile
    [Header("Offset de Construcción")]
    [SerializeField] private Vector3 buildingOffset = new Vector3(0, 0.5f, 0);

    private void Start()
    {
        if (meshRenderer == null)
        {
            meshRenderer = GetComponent<MeshRenderer>();
        }

        defaultColor = meshRenderer.material.color;
    }

    private void OnMouseEnter()
    {
        meshRenderer.material.color = hoverColor;
    }

    private void OnMouseExit()
    {
        meshRenderer.material.color = defaultColor;
    }

    public void SelectTile()
    {
        if (isOccupied)
        {
            Debug.Log("Ya hay un edificio en este tile.");
            return;
        }

        // Mostrar el menú de construcción
        BuildMenu.instance.OpenMenu(this);
    }

    public void PlaceBuilding(GameObject prefab)
    {
        if (prefab == null)
        {
            Debug.LogError("Prefab es NULL. Asegúrate de asignarlo en BuildMenu.");
            return;
        }

        // Instanciar el edificio con offset
        buildingInstance = Instantiate(prefab, transform.position + buildingOffset, Quaternion.identity);
        isOccupied = true;
        Debug.Log("Edificio construido en el tile con offset.");
    }
}