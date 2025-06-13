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
    public Animator animator;
    private bool onMovement;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindWithTag("Objetivo Enemigos").transform;
        animator = GetComponent<Animator>();
        onMovement = true;
    }
    void Update()
    {
        agent.destination = target.position;
        

        animator.SetBool("onMovement", onMovement);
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
            other.gameObject.GetComponent<Catapulta>().targetEnemy = transform;

        }
    }
}
