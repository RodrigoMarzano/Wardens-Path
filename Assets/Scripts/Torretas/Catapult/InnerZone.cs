using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InnerZone : MonoBehaviour
{
    private List<Transform> inInnerZone;
    private void Start()
    {
        inInnerZone = GetComponentInParent<Turrets>().nonShootableTargets;
    }
    private void OnTriggerEnter(Collider other)
    {
        if(!inInnerZone.Contains(other.transform))
            inInnerZone.Add(other.transform);
    }

    private void OnTriggerExit(Collider other)
    {
        if (inInnerZone.Contains(other.transform))
            inInnerZone.Remove(other.transform);
    }
}
