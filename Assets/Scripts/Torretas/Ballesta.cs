using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Ballesta : MonoBehaviour
{
    [Header("Configuración")]
    public float detectionRange = 10f;
    public float viewAngle = 90f;
    public float bulletSpeed = 20f;
    public float timeBetweenShots = 1.5f;

    [Header("Disparo")]
    public GameObject bulletPrefab;
    public Transform shootPoint;

    [Header("Efectos")]
    public AudioClip shootSound;
    private AudioSource audioSource;

    [Header("Debug")]
    public Color gizmoColor = new Color(1f, 0.5f, 0f, 0.25f);

    private List<Transform> enemiesInRange = new List<Transform>();
    private float lastShotTime = -Mathf.Infinity;
    private Animator animator;
    private bool isShooting = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isShooting) return;

        enemiesInRange.RemoveAll(e => e == null);

        if (enemiesInRange.Count == 0)
        {
            if (animator != null)
                animator.SetTrigger("Idle");
            return;
        }

        Transform target = enemiesInRange[0];
        if (target == null) return;

        Vector3 directionToTarget = (target.position - transform.position).normalized;

        // Girar solo en el eje Y
        Vector3 lookDirection = directionToTarget;
        lookDirection.y = 0f;
        Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);

        float distanceToTarget = Vector3.Distance(transform.position, target.position);
        float angleToTarget = Vector3.Angle(transform.forward, directionToTarget);

        if (distanceToTarget <= detectionRange && angleToTarget <= viewAngle * 0.5f)
        {
            if (Time.time >= lastShotTime + timeBetweenShots)
            {
                StartCoroutine(ShootRoutine(target));
            }
        }
        else
        {
            if (animator != null)
                animator.SetTrigger("Idle");
        }
    }

    IEnumerator ShootRoutine(Transform target)
    {
        isShooting = true;
        if (animator != null)
            animator.SetTrigger("Shoot");

        yield return new WaitForSeconds(0.5f); // espera animación de preparación

        PlaySound(shootSound);

        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 shootDir = (target.position - shootPoint.position).normalized;
            rb.velocity = shootDir * bulletSpeed;
        }

        Destroy(bullet, 5f); // limpiar la bala luego de un tiempo
        lastShotTime = Time.time;
        isShooting = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemigo"))
        {

            Debug.Log("Choco");

            Transform enemy = collision.transform;
            if (!enemiesInRange.Contains(enemy))
            {
                enemiesInRange.Add(enemy);
            }
        }
    }


    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemigo"))
        {

            Transform enemy = collision.transform;
            enemiesInRange.Remove(enemy);
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    // Función futura para aplicar daño
    void ApplyDamage(GameObject enemy)
    {
        // TODO: implementar sistema de daño aquí
    }

    // Dibuja el rango de visión en escena
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Ángulo de visión (solo como referencia)
        Vector3 forward = transform.forward * detectionRange;
        Quaternion leftRotation = Quaternion.Euler(0, -viewAngle * 0.5f, 0);
        Quaternion rightRotation = Quaternion.Euler(0, viewAngle * 0.5f, 0);
        Vector3 left = leftRotation * forward;
        Vector3 right = rightRotation * forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, left);
        Gizmos.DrawRay(transform.position, right);
    }
}
