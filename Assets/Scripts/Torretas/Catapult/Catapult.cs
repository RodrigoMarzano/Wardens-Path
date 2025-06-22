using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class Catapult : Turrets
{
    [Header("References")]
    [SerializeField] private SphereCollider innerNoFireZone;
    protected override void Start()
    {
        base.Start();
        levelCap = Blacksmith.instance.CatapultLevel;
    }
    public override void Upgrade()
    {
        base.Upgrade();
        if (!canUpgrade)
            return;
        damage = Mathf.Round(damage * 1.6f);
        attackSpeed *= 1.2f;
        range.radius += 1f;
        canUpgrade = false;
    }
    protected override void ShootRoutine()
    {
        isShooting = true;
        if (target == null)
            return;
        NavMeshAgent agent = target.GetComponent<NavMeshAgent>();
        Vector3 enemyVel = (agent != null) ? agent.velocity : Vector3.zero;
        Vector3 futurePos = target.position + enemyVel * projectileVelocity;
        Vector3 d = futurePos - shootPoint.position;
        float t = projectileVelocity;
        float g = Physics.gravity.y;
        float vx = d.x / t;
        float vz = d.z / t;
        float vy = (d.y - 0.5f * g * t * t) / t;
        Vector3 initialVelocity = new(vx, vy, vz);
        GameObject proj = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
        proj.GetComponent<Projectile>().Initialize(damage);
        proj.GetComponent<Rigidbody>().velocity = initialVelocity;
        lastShotTime = Time.time;
        isShooting = false;
    }
}
