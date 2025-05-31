using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    [SerializeField] private float walkSpeed;

    private Vector3 movment;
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
        controller.Move(movment * walkSpeed * Time.deltaTime);
    }
}
