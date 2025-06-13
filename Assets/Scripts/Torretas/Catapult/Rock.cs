using UnityEngine;

public class Rock : MonoBehaviour
{
    [HideInInspector] public int damage;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void OnTriggerEnter(Collider other)
    {
        other.TryGetComponent<EnemyHealth>(out EnemyHealth en);
        if (en != null)
            en.TakeDamage(damage);
    }
    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject, 1.5f); // Se destruye tras impactar
    }
}