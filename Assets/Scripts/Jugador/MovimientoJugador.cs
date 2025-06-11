using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    [SerializeField] private float walkSpeed;
    [SerializeField] private LayerMask terreno;

    private Vector3 movment;
    private Vector3 lastMovment;
    private CharacterController controller;
    
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        MovementInputs();
        MovePlayer();
    }

    private void MovementInputs()
    {
        movment = new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
    }
    private void MovePlayer()
    {
        if (Physics.Raycast(transform.position, Vector3.down, 1f, terreno) || movment == -lastMovment)
        {
            controller.Move(movment * walkSpeed * Time.deltaTime);
            lastMovment = movment;
        }
    }
}
