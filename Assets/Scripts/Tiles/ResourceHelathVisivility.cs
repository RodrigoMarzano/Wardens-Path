using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceHelathVisivility : MonoBehaviour
{
    private ResourceTile rt;
    private void Start()
    {
        rt = GetComponentInParent<ResourceTile>();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && rt.healthBar != null)
            rt.isInRange?.Invoke(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && rt.healthBar != null)
            rt.isInRange?.Invoke(false);
    }
}
