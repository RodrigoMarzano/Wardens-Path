using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(AudioSource))]
public class Catapult : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private SphereCollider outerDetectionZone;
    [SerializeField] private SphereCollider innerNoFireZone;

    [Header("Attributes")]
    [SerializeField] private int damage = 20;
    [SerializeField] private float projectileVelocity = 20f;
    [SerializeField] private float timeBetweenShots = 1.5f;
    [SerializeField] private float projectileLifetime = 4f;
    [SerializeField] private float launchAngle = 45f;
    [SerializeField] private Vector3 offsetDisparo = new(0.5f, -0.3f, 0.5f);


    private float lastShotTime = -Mathf.Infinity;
    private bool isShooting = false;

    [HideInInspector] public Transform targetEnemy;

    void Update()
    {
        if (isShooting || targetEnemy == null) return;

        Vector3 directionToTarget = (targetEnemy.position - transform.position).normalized;
        directionToTarget.y = 0f;
        Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);

        float distanceToTarget = Vector3.Distance(targetEnemy.position, transform.position);
        if (distanceToTarget <= innerNoFireZone.radius) return;

        
        if (Time.time >= lastShotTime + timeBetweenShots)
        {
            StartCoroutine(ShootRoutine(targetEnemy));
        }
    }

    IEnumerator ShootRoutine(Transform target)
    {
        isShooting = true;
        yield return new WaitForSeconds(0.5f);

        NavMeshAgent enemyAgent = target.GetComponent<NavMeshAgent>();
        Vector3 enemyVelocity = Vector3.zero;

        if (enemyAgent != null)
        {
            enemyVelocity = enemyAgent.velocity; 
        }

        
        float g = Physics.gravity.magnitude;
        float initialHeight = shootPoint.position.y;
        float targetHeight = target.position.y;
        float verticalDistance = Mathf.Abs(targetHeight - initialHeight);
        float horizontalDistance = Vector3.Distance(new Vector3(target.position.x, 0, target.position.z),
                                                    new Vector3(shootPoint.position.x, 0, shootPoint.position.z));

        float timeToTarget = Mathf.Sqrt((0 * verticalDistance) / g) + (horizontalDistance / projectileVelocity);

        //Vector3 offset = new Vector3(-0.5f, 0f, 2f); 
        Vector3 predictedPosition = target.position + (enemyVelocity * timeToTarget) + offsetDisparo;

        GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        projectile.GetComponent<Rock>().damage = damage; 

        if (rb != null)
        {
            Vector3 shootDir = predictedPosition - shootPoint.position;
            float launchSpeed = Mathf.Sqrt(horizontalDistance * g / Mathf.Sin(2 * launchAngle * Mathf.Deg2Rad));
            Vector3 velocityVector = new Vector3(shootDir.x, Mathf.Tan(launchAngle * Mathf.Deg2Rad) * horizontalDistance, shootDir.z).normalized * launchSpeed;

            rb.velocity = velocityVector;
        }

        Destroy(projectile, projectileLifetime);
        lastShotTime = Time.time;
        isShooting = false;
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
}