using System.Collections;
using UnityEngine;

public class Cannon : Turrets
{
    protected override void Start()
    {
        base.Start();
        upgradeLevel = Blacksmith.instance.CannonLevel;
    }
    protected override void ShootRoutine()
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