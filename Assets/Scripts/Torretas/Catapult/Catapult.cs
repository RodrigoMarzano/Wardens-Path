using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(AudioSource))]
public class Catapult : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private SphereCollider innerNoFireZone;

    [Header("Attributes")]
    [SerializeField] private int damage = 20;
    [SerializeField] private float timeBetweenShots = 1.5f;
    [SerializeField] private float projectileLifetime = 15f;
    [SerializeField] private float flightTime = 4f;

    private float lastShotTime = -Mathf.Infinity;
    private bool isShooting = false;

    [HideInInspector] public Transform targetEnemy;

    void Update()
    {
        if (isShooting || targetEnemy == null) return;

        // No disparamos si el objetivo está demasiado cerca
        if (Vector3.Distance(transform.position, targetEnemy.position) <= innerNoFireZone.radius)
            return;

        if (Time.time >= lastShotTime + timeBetweenShots)
            StartCoroutine(ShootRoutine());
    }

    IEnumerator ShootRoutine()
    {
        isShooting = true;
        yield return new WaitForSeconds(0.5f);
        NavMeshAgent agent = targetEnemy.GetComponent<NavMeshAgent>();
        Vector3 enemyVel = (agent != null) ? agent.velocity : Vector3.zero;
        Vector3 futurePos = targetEnemy.position + enemyVel * flightTime;
        Vector3 d = futurePos - shootPoint.position;
        float t = flightTime;
        float g = Physics.gravity.y;
        float vx = d.x / t;
        float vz = d.z / t;
        float vy = (d.y - 0.5f * g * t * t) / t;
        Vector3 initialVelocity = new Vector3(vx, vy, vz);
        GameObject proj = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        proj.GetComponent<Rock>().damage = damage;
        rb.velocity = initialVelocity;
        Destroy(proj, projectileLifetime);
        lastShotTime = Time.time;
        isShooting = false;
    }
}
/*  private void OnTriggerEnter(Collider other)
  {
      if ((other.CompareTag("Enemy") || other.gameObject.GetComponent<Collider>() != null) &&
          !innerNoFireZone.bounds.Contains(other.transform.position))
      {
          targetEnemy = other.transform;
      }
  }

  private void OnTriggerExit(Collider other)
  {
      if (other.CompareTag("Enemy") || other.gameObject.GetComponent<Collider>() != null)
      {
          targetEnemy = null;
      }
  }*/
