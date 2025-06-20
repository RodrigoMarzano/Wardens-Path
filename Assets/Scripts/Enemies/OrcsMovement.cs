using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class OrcsMovement : MonoBehaviour
{
    [HideInInspector] public Transform target;
    private NavMeshAgent agent;
    private Animator animator;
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
}
