using UnityEngine;

public class FreeCameraController : MonoBehaviour
{
    [Header("Velocidades")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 10f;

    [Header("Zoom")]
    [SerializeField] private float minZoom = 2f;
    [SerializeField] private float maxZoom = 10f;

    [Header("Offset del ángulo")]
    [Range(-20, 20)]
    [SerializeField] private float yOffset = 8f;
    [Range(-20, 20)]
    [SerializeField] private float zOffset = -4f;

    [Header("Terreno válido")]
    [SerializeField] private LayerMask groundMask;

    private Camera cam;
    private float scrollDelta;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        if (!GameState.isFreeCameraActive) return;

        HandleMovement();
        HandleZoom();
        ApplyOffsetAngle();
    }

    private void HandleMovement()
    {
        Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        if (input == Vector3.zero) return;

        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        Vector3 direction = transform.forward * input.z + transform.right * input.x;
        direction.y = 0;

        Vector3 nextPos = transform.position + direction.normalized * speed * Time.deltaTime;

        if (Physics.Raycast(nextPos, Vector3.down, 3f, groundMask))
        {
            transform.position = nextPos;
        }
    }

    private void HandleZoom()
    {
        scrollDelta = Input.GetAxis("Mouse ScrollWheel");
        if (scrollDelta != 0)
        {
            cam.orthographicSize -= scrollDelta;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
        }
    }

    private void ApplyOffsetAngle()
    {
        
        Vector3 offsetPos = transform.position + new Vector3(0, yOffset, zOffset);
        cam.transform.position = offsetPos;
    }
}