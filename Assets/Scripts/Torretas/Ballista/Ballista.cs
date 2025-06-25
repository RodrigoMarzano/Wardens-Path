using System.Collections;
using System.Linq;
using UnityEngine;

public class Ballista : Turrets
{
    protected override void Start()
    {
        base.Start();
        levelCap = Blacksmith.instance.BallistaLevel;
    }
    public override void Upgrade()
    {
        base.Upgrade();
        if (!canUpgrade)
            return;
        damage = Mathf.Round(damage * 1.8f);
        attackSpeed *= 1.5f;
        range.radius += .3f;
        canUpgrade = false;
    }
    protected override void ShootRoutine()
    {
        if (target == null)
            return;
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