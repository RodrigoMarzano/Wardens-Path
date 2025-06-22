using System.Collections;
using System.Linq;
using UnityEngine;

public class Ballista : Turrets
{
    protected override void Start()
    {
        base.Start();
        upgradeLevel = Blacksmith.instance.BallistaLevel;
    }
    protected override void ShootRoutine()
    {
        isShooting = true;
        GameObject proj = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
        proj.GetComponent<Bolt>().InitializeBolt(damage, target, projectileVelocity);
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