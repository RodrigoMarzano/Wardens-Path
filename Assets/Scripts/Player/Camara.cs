using UnityEngine;

public class Camara : MonoBehaviour
{
    [Header("Offsets")]
    [Range(-20, 20)]
    [SerializeField] private float yOffset = 8f;
    [Range(-20, 20)]
    [SerializeField] private float zOffset = -4f;

    [Header("Zoom")]
    [Range(0, 15)]
    [SerializeField] private float minZoom = 2f;
    [Range(0, 15)]
    [SerializeField] private float maxZoom = 10f;

    [Header("Modo libre")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 10f;
    [SerializeField] private LayerMask groundMask;

    private float scrollWheel;
    private Camera cam;
    private Transform jugador;
    private bool wasFreeCameraActive = false;
    private Transform freeCamSpawn;


    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player").transform;
        cam = GetComponent<Camera>();
        GameObject spawnObj = GameObject.Find("FreeCamSpawn");
        if (spawnObj != null)
            freeCamSpawn = spawnObj.transform;
        
    }


    void Update()
    {
        HandleZoom();

        if (GameState.isFreeCameraActive)
        {
            if (!wasFreeCameraActive)
            {
                TeleportToFreeCamSpawn();
                wasFreeCameraActive = true;
            }
            HandleFreeMovement();
        }
        else
        {
            wasFreeCameraActive = false;
            FollowPlayer();
        }
    }


    private void TeleportToFreeCamSpawn()
    {
        if (freeCamSpawn != null)
        {
            transform.position = freeCamSpawn.position;
        }
    }


    private void HandleZoom()
    {
        scrollWheel = Input.GetAxis("Mouse ScrollWheel");
        if (scrollWheel != 0)
        {
            cam.orthographicSize -= scrollWheel;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
        }
    }

    private void FollowPlayer()
    {
        Vector3 newPos = new Vector3(
            jugador.position.x,
            jugador.position.y + yOffset,
            jugador.position.z + zOffset
        );
        transform.position = newPos;
    }

    private void HandleFreeMovement()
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
}