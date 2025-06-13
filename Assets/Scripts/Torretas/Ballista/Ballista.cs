using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Ballista : MonoBehaviour
{
    [Header("References")]
    public GameObject projectilePrefab;
    public Transform shootPoint;
    public Collider detectionZone;

    [Header("Attributes")]
    [SerializeField] private float projectileVelocity = 5f;
    [SerializeField] private float projectileLifetime = 8f;
    [SerializeField] private float timeBetweenShots = 1.5f;
    [SerializeField] private int damage;

    //[Header("Efectos")]
    //public AudioClip shootSound;
    // private AudioSource audioSource;

    private float lastShotTime = -Mathf.Infinity;
    private Transform targetEnemy;
    private Animator animator;
    private bool isShooting = false;

    void Start()
    {
        //  animator = GetComponent<Animator>();
        // audioSource = GetComponent<AudioSource>();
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
        // if (animator != null) animator.SetTrigger("Shoot");

        yield return new WaitForSeconds(timeBetweenShots);

        // PlaySound(shootSound);

        GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
        projectile.GetComponent<Bolt>().Initialize(target, projectileVelocity, damage);
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb != null && targetEnemy != null)
        {
            Vector3 shootDir = (target.position - shootPoint.position).normalized;
            rb.velocity = shootDir * projectileVelocity;
        }

        Destroy(projectile, projectileLifetime);
        lastShotTime = Time.time;
        isShooting = false;
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Enemy"))
        {
            targetEnemy = other.transform;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            targetEnemy = null;
        }
    }

    /* void PlaySound(AudioClip clip)
     {
         if (clip != null)
         {
             audioSource.PlayOneShot(clip);
         }
     }*/
}