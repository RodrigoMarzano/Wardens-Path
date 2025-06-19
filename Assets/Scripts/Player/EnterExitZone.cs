using System.Collections.Generic;
using UnityEngine;

public class EnterExitZone : MonoBehaviour
{
    [System.Serializable]
    public class ZoneLink
    {
        public string id;
        public Transform destination;
    }

    [SerializeField] private List<ZoneLink> linkedZones = new List<ZoneLink>();
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float cooldown = 1f;

    private bool canTeleport = true;

    public void RequestTeleport(string id, GameObject player)
    {
        if (!canTeleport || !player.CompareTag(playerTag)) return;

        foreach (var zone in linkedZones)
        {
            if (zone.id == id)
            {
                var cc = player.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;

                player.transform.position = zone.destination.position;

                if (cc != null) cc.enabled = true;

                StartCoroutine(Cooldown());
                return;
            }
        }
    }

    private System.Collections.IEnumerator Cooldown()
    {
        canTeleport = false;
        yield return new WaitForSeconds(cooldown);
        canTeleport = true;
    }
}
