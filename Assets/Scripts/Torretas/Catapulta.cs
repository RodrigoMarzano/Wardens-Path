using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Catapulta : MonoBehaviour
{
    [Header("Configuración")]
    public float timeBetweenShots = 1.5f;
    public float launchAngle = 45f;

    [Header("Disparo")]
    public GameObject bulletPrefab;
    public Transform shootPoint;

    [Header("Zona de detección")]
    public Collider detectionZone;

    public Transform targetEnemy;
    private float lastShotTime = -Mathf.Infinity;
    private bool isShooting = false;

    void Start()
    {
        if (detectionZone == null)
            Debug.LogError("Falta asignar la zona de detección.");
    }

    void Update()
    {
        if (isShooting || targetEnemy == null) return;

        Vector3 directionToTarget = (targetEnemy.position - transform.position).normalized;
        directionToTarget.y = 0f;
        Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);

        if (Time.time >= lastShotTime + timeBetweenShots)
        {
            StartCoroutine(ShootRoutine(targetEnemy));
        }
    }

    IEnumerator ShootRoutine(Transform target)
    {
        isShooting = true;
        yield return new WaitForSeconds(0.5f);

        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 shootDir = target.position - shootPoint.position;
            float distance = shootDir.magnitude;
            float g = Physics.gravity.magnitude;
            float angleRad = launchAngle * Mathf.Deg2Rad;
            float velocity = Mathf.Sqrt(distance * g / Mathf.Sin(2 * angleRad));

            Vector3 velocityVector = new Vector3(shootDir.x, Mathf.Tan(angleRad) * distance, shootDir.z).normalized * velocity;
            rb.velocity = velocityVector;
        }

        Destroy(bullet, 3f);
        lastShotTime = Time.time;
        isShooting = false;
    }

   /* private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemigo") || other.gameObject.GetComponent<Collider>() != null)
        {
            targetEnemy = other.transform;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemigo") || other.gameObject.GetComponent<Collider>() != null)
        {
            targetEnemy = null;
        }
    }*/
}