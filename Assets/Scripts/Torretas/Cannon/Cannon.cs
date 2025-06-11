using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Cannon : MonoBehaviour
{
    [Header("Configuración")]
    public float bulletSpeed = 20f;
    public float timeBetweenShots = 1.5f;

    [Header("Disparo")]
    public GameObject bulletPrefab;
    public Transform shootPoint;

    public Transform targetEnemy;
    private float lastShotTime = -Mathf.Infinity;
    private bool isShooting = false;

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

        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 shootDir = (target.position - shootPoint.position).normalized;
            rb.velocity = shootDir * bulletSpeed;
        }

       // Destroy(bullet, 3f);
        lastShotTime = Time.time;
        isShooting = false;
    }

    public void SetTarget(Transform enemy)
    {
        targetEnemy = enemy;
    }

    public void ClearTarget()
    {
        targetEnemy = null;
    }
}