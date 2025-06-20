using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Cannon : Turrets
{
    protected override void ShootTarget()
    {
        Vector3 directionToTarget = (target.position - transform.position).normalized;
        directionToTarget.y = 0f;
        Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);
        if (Time.time >= lastShotTime + timeBetweenShots)
            ShootRoutine();
    }
    private void ShootRoutine()
    {
        isShooting = true;
        GameObject proj = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
        proj.GetComponent<Projectile>().Initialize(damage);
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb != null && target != null)
        {
            Vector3 shootDir = (target.position - shootPoint.position).normalized;
            rb.velocity = shootDir * projectileVelocity;
        }

        lastShotTime = Time.time;
        isShooting = false;
    }
}