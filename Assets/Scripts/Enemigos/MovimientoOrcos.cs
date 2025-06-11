using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class MovimientoOrcos : MonoBehaviour
{
    [SerializeField] private float danio;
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

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == target.gameObject)
        {
            other.gameObject.GetComponentInParent<BaseVida>().PerderVida(danio);
            Destroy(gameObject);
        }
        if (other.CompareTag("Catapulta"))
        {
            other.gameObject.GetComponent<Catapulta>().targetEnemy=transform;
            
        }
    }
}
