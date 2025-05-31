using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;

public class Camara : MonoBehaviour
{
    [Header("Atributos")]
    [Range(-20, 20)]
    [SerializeField] private float xOffset;
    [Range(-20, 20)]
    [SerializeField] private float yOffset;
    [Range(-20, 20)]
    [SerializeField] private float zOffset;

    Vector3 jugador;
    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Jugador").transform.position;
    }

    void Update()
    {
        transform.position = new Vector3(jugador.x+xOffset,jugador.y+yOffset,jugador.z+zOffset);
    }
}
