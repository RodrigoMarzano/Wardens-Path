using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float walkSpeed;
    [SerializeField] private LayerMask environment;

    private CharacterController controller;
    private Animator animator;
    private Vector3 movment;
    private Vector3 lastMovment;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        MovementInputs();
        MovePlayer();
    }

    private void MovementInputs()
    {
        movment = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

        // Animaciones
        animator.SetFloat("MoveX", movment.x);
        animator.SetFloat("MoveY", movment.z);
    }

    private void MovePlayer()
    {
        if (Physics.Raycast(transform.position, Vector3.down, 1f, environment) || movment == -lastMovment)
        {
            controller.Move(movment * walkSpeed * Time.deltaTime);
            lastMovment = movment;
        }
    }
}
