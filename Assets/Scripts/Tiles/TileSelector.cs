using UnityEngine;

public class TileSelector : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // Verificar si el Raycast impacta en un objeto
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider != null) // Evita referencias nulas
                {
                    Tile tile = hit.collider.GetComponent<Tile>();

                    if (tile != null)
                    {
                        tile.SelectTile(); // Llama al método de selección en la casilla
                    }
                    else
                    {
                        Debug.LogWarning("El objeto clickeado no tiene el script Tile.");
                    }
                }
                else
                {
                    Debug.LogWarning("Raycast golpeó algo pero su Collider es nulo.");
                }
            }
            else
            {
                Debug.LogWarning("No se detectó ningún objeto con el Raycast.");
            }
        }
    }
}