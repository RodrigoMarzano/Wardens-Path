using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class OrcsMovement : MonoBehaviour
{
    [SerializeField] private float damage;
    private NavMeshAgent agent;
    private Animator animator;
    private Transform target;
    private bool onMovement;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindWithTag("Base").transform;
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
            other.gameObject.GetComponentInParent<VillageWallsHealth>().LoseHealth(damage);
            Destroy(gameObject);
        }
        if (other.CompareTag("Catapult"))
        {
            other.gameObject.GetComponent<Catapult>().targetEnemy = transform;
        }
        if (other.CompareTag("Cannon"))
        {
            other.gameObject.GetComponent<Cannon>().targetEnemy = transform;
        }
    }
}
