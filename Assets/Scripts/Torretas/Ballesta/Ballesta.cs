using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Ballesta : MonoBehaviour
{
    [Header("Configuración")]
    public float bulletSpeed = 20f;
    public float timeBetweenShots = 1.5f;

    [Header("Disparo")]
    public GameObject bulletPrefab;
    public Transform shootPoint;

    [Header("Zona de detección")]
    public Collider detectionZone;

    //[Header("Efectos")]
    //public AudioClip shootSound;
   // private AudioSource audioSource;

    private Transform targetEnemy;
    private float lastShotTime = -Mathf.Infinity;
    private Animator animator;
    private bool isShooting = false;

    void Start()
    {
        //  animator = GetComponent<Animator>();
        // audioSource = GetComponent<AudioSource>();


        //if (detectionZone == null) 
            //Debug.LogError("Falta asignar la zona de detección.");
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

        yield return new WaitForSeconds(0.5f);

        // PlaySound(shootSound);

        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
        var arrow = bullet.GetComponent<Bullet>();
        arrow.target = targetEnemy;
        arrow.bulletVelocity = bulletSpeed;
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null && targetEnemy != null)
        {
            Vector3 shootDir = (target.position - shootPoint.position).normalized;
            rb.velocity = shootDir * bulletSpeed;
        }

        Destroy(bullet, 3f);
        lastShotTime = Time.time;
        isShooting = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Enemigo"))
        {
         
            targetEnemy = other.transform;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemigo"))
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