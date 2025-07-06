using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FogManager : MonoBehaviour
{
    private List<GameObject> stages = new();
    private Dictionary<MeshRenderer, Color> originalColors = new();

    private void Start()
    {
        GameObject stagesParent = GameObject.Find("Stages");
        stages = stagesParent.GetComponentsInChildren<Transform>()
            .Where(t => t != stagesParent.transform).Select(t => t.gameObject).ToList();
        foreach (GameObject stage in stages)
        {
            List<MeshRenderer> meshes = stage.GetComponentsInChildren<MeshRenderer>().ToList();
            stage.GetComponentsInChildren<TurretTile>().ToList().ForEach(rt => rt.enabled = false);
            stage.GetComponentsInChildren<ResourceTile>().ToList().ForEach(rt => rt.enabled = false);
            foreach (MeshRenderer mesh in meshes)
            {
                if (!originalColors.ContainsKey(mesh))
                    originalColors[mesh] = mesh.material.color;
                mesh.material.color = Color.black;
            }
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
            UnlockStage(stages[0]);
    }
    public void UnlockStage(GameObject stageToUnlock)
    {
        List<MeshRenderer> meshes = stageToUnlock.GetComponentsInChildren<MeshRenderer>().ToList();
        stageToUnlock.GetComponentsInChildren<TurretTile>().ToList().ForEach(rt => rt.enabled = true);
        stageToUnlock.GetComponentsInChildren<ResourceTile>().ToList().ForEach(rt => rt.enabled = true);
        foreach (MeshRenderer mesh in meshes)
        {
            if (originalColors.ContainsKey(mesh))
                mesh.material.color = originalColors[mesh];
        }
    }
    public void RestoreAllStages()
    {
        foreach (var kvp in originalColors)
        {
            MeshRenderer mesh = kvp.Key;
            Color originalColor = kvp.Value;
            if (mesh != null)
                mesh.material.color = originalColor;
        }
    }
}