using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEditor.SearchService;
using UnityEngine;

public class Camara : MonoBehaviour
{
    [Header("Offsets")]
    [Range(-20, 20)]
    [SerializeField] private float yOffset;
    [Range(-20, 20)]
    [SerializeField] private float zOffset;
    [Header("Zooms")]
    [Range(0, 15)]
    [SerializeField] private float minZoom = 1;
    [Range(0, 15)]
    [SerializeField] private float maxZoom = 10;

    private float scrollWheel;
    private Transform jugador;
    private Camera cam;
    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Character").transform;
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        WheelInputs();
        ApplyZoom();
        MoveCamera();
    }

    private void MoveCamera()
    {
        Vector3 cameraMovement = new Vector3(jugador.position.x, jugador.position.y + yOffset, jugador.position.z + zOffset);
        transform.position = cameraMovement;
    }
    private void WheelInputs()
    {
       scrollWheel = Input.GetAxis("Mouse ScrollWheel");
    }
    private void ApplyZoom()
    {
        if (scrollWheel != 0)
        {
            cam.orthographicSize -= scrollWheel;
            if (cam.orthographicSize < minZoom)
            {
                cam.orthographicSize = minZoom;
            }
            else if (cam.orthographicSize > maxZoom)
            {
                cam.orthographicSize = maxZoom;
            }
        }
    }
}
