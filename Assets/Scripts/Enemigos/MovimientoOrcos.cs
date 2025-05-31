using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class MovimientoOrcos : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform target;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindWithTag("Objetivo Enemigos").transform;
    }

    void Update()
    {
        agent.destination = target.position;
    }
}
