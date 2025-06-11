using UnityEngine;

public class Roca : MonoBehaviour
{
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject, 1.5f); // Se destruye tras impactar
    }
}