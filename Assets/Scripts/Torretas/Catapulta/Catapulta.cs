using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(AudioSource))]
public class Catapulta : MonoBehaviour
{
    [Header("Configuración")]
  public float bulletSpeed = 20f;
    public float timeBetweenShots = 1.5f;
    public float launchAngle = 45f;

    [Header("Disparo")]
    public GameObject bulletPrefab;
    public Transform shootPoint;

    [Header("Zonas de detección")]
    public SphereCollider outerDetectionZone; 
    public SphereCollider innerNoFireZone;   

    public Transform targetEnemy;
    private float lastShotTime = -Mathf.Infinity;
    private bool isShooting = false;

    public Vector3 offsetDisparo = new Vector3(0.5f, -0.3f, 0.5f);

    void Start()
    {
        if (outerDetectionZone == null || innerNoFireZone == null)
            Debug.LogError("Falta asignar una de las zonas de detección.");
    }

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

        
        float timeToTarget = Mathf.Sqrt((0 * verticalDistance) / g) + (horizontalDistance / bulletSpeed);

       
        //Vector3 offset = new Vector3(-0.5f, 0f, 2f); 
        Vector3 predictedPosition = target.position + (enemyVelocity * timeToTarget) + offsetDisparo;

        
        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 shootDir = predictedPosition - shootPoint.position;
            float launchSpeed = Mathf.Sqrt(horizontalDistance * g / Mathf.Sin(2 * launchAngle * Mathf.Deg2Rad));
            Vector3 velocityVector = new Vector3(shootDir.x, Mathf.Tan(launchAngle * Mathf.Deg2Rad) * horizontalDistance, shootDir.z).normalized * launchSpeed;

            rb.velocity = velocityVector;
        }

        Destroy(bullet, 2f);
        lastShotTime = Time.time;
        isShooting = false;
    }

    /*  private void OnTriggerEnter(Collider other)
      {
          if ((other.CompareTag("Enemigo") || other.gameObject.GetComponent<Collider>() != null) &&
              !innerNoFireZone.bounds.Contains(other.transform.position))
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