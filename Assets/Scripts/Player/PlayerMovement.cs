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
        if (!GameState.canPlayerMove) return;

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
        if (movment == Vector3.zero) return;

        Vector3 moveDir = movment.normalized;
        Vector3 checkPosCurrent = transform.position;
        Vector3 checkPosNext = transform.position + moveDir * 0.3f;

        bool groundBelowCurrent = GroundCheck(checkPosCurrent);
        bool groundBelowNext = GroundCheck(checkPosNext);

        if ((groundBelowCurrent && groundBelowNext) || movment == -lastMovment)
        {
            controller.Move(moveDir * walkSpeed * Time.deltaTime);
            lastMovment = movment;
            Quaternion toRotation = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, 720 * Time.deltaTime);
        }
    }

    private bool GroundCheck(Vector3 position)
    {
        Vector3[] offsets = {
        Vector3.zero,
        transform.right * 0.08f,
        -transform.right * 0.08f,
        transform.forward * 0.08f,
        -transform.forward * 0.08f
    };
        foreach (var offset in offsets)
        {
            Vector3 origin = position + offset;
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 1.5f, environment)
                && hit.collider.CompareTag("Ground"))
            {
                Debug.DrawRay(origin, Vector3.down * 1.5f, Color.green, 0.1f);
                return true;
            }

            Debug.DrawRay(origin, Vector3.down * 1.5f, Color.red, 0.1f);
        }

        return false;
    }
}
