using UnityEngine;

public class CannonDetectorDetecter : MonoBehaviour
{
    public Cannon cannon; 

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Enemigo"))
        {
           
            cannon.SetTarget(other.transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemigo"))
        {
            cannon.ClearTarget();
        }
    }
}