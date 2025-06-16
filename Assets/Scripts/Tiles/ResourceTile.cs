using System.Collections.Generic;
using UnityEngine;

public class ResourceTile : MonoBehaviour
{
    [System.Serializable]
    public class TileState
    {
        public string name;
        public Mesh mesh;
        public MeshCollider meshCollider;
    }

    public MeshFilter meshFilter;
    public MeshCollider meshCollider;
    public List<TileState> tileStates;

    private int currentState = 0;

    public void SetState(int index)
    {
        if (index < 0 || index >= tileStates.Count) return;

        currentState = index;
        meshFilter.mesh = tileStates[index].mesh;
        meshCollider.sharedMesh = tileStates[index].mesh;
    }

    public int GetCurrentState() => currentState;
}