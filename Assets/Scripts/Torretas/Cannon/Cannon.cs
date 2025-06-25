using System.Collections;
using UnityEngine;

public class Cannon : Turrets
{
    protected override void Start()
    {
        base.Start();
        levelCap = Blacksmith.instance.CannonLevel;
    }
    public override void Upgrade()
    {
        base.Upgrade();
        if (!canUpgrade)
            return;
        damage = Mathf.Round(damage * 1.4f);
        attackSpeed *= 1.3f;
        range.radius += .7f;
        canUpgrade = false;
    }
    protected override void ShootRoutine()
    {
        if (target == null) 
            return;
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