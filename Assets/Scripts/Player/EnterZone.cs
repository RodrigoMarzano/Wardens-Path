using UnityEngine;

public class EnterZone : MonoBehaviour
{
    [SerializeField] private string zoneId;
    [SerializeField] private EnterExitZone controller;

    private void OnTriggerEnter(Collider other)
    {
        controller.RequestTeleport(zoneId, other.gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
#if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 0.5f, zoneId);
#endif
    }
}
