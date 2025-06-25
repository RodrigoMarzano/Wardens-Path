using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.UIElements;

public abstract class Turrets : MonoBehaviour
{
    public class RemoveEnemy : UnityEvent<Transform> { }

    [Header("References")]
    [SerializeField] protected GameObject projectilePrefab;
    [SerializeField] protected Transform shootPoint;
    [SerializeField] protected SphereCollider range;

    [Header("Attributes")]
    [SerializeField] protected float goldCost = 50; 
    [SerializeField] protected float upgradeScaleFactor = 1.4f; 
    [SerializeField] protected float damage;
    [SerializeField] protected float projectileVelocity = 5f;
    [SerializeField] protected float attackSpeed = 1f;

    [HideInInspector] public List<Transform> nonShootableTargets;
    [HideInInspector] public RemoveEnemy enemyDeath = new();
    [HideInInspector] public int levelCap = 0;

    public float UpgradePrice { get; protected set; } = 0;
    public float GoldSpent { get; protected set; } = 0;
    protected float lastShotTime = -Mathf.Infinity;
    protected bool isShooting = false;
    protected bool canUpgrade = false;
    protected int level = 0;
    protected Transform target;
    
    private List<Transform> targetEnemies = new();

    protected virtual void Start()
    {
        UpgradePrice = goldCost;
        UpdatePrice();
        Blacksmith.instance.turrets.Add(this);
        enemyDeath.AddListener((Transform tf) => targetEnemies.Remove(tf));
    }
    private void Update()
    {
        targetEnemies.RemoveAll(te => te == null);
        if (isShooting || targetEnemies.Count == 0) return;
        SelectTarget(targetEnemies);
        ShootTarget();
    }
    private void ShootTarget()
    {
        if (target == null) return;
        Vector3 directionToTarget = (target.position - transform.position).normalized;
        directionToTarget.y = 0f;
        Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);
        if (Time.time >= lastShotTime + (1/attackSpeed))
            ShootRoutine();
    }
    protected virtual void ShootRoutine() { }
    public virtual void Upgrade() 
    {
        if (levelCap > level)
            if (canUpgrade = ResourceManager.Instance.TrySpendGold(UpgradePrice))
            {
                UpdatePrice();
                level++;
            }
    }
    private void UpdatePrice()
    {
        GoldSpent += UpgradePrice;
        UpgradePrice = Mathf.Round(UpgradePrice * upgradeScaleFactor);
    }
    private void SelectTarget(List<Transform> tl)
    {
        float closest = Mathf.Infinity;
        foreach (Transform t in tl)
        {
            if (nonShootableTargets.Contains(t)) continue;
            t.gameObject.TryGetComponent<NavMeshAgent>(out NavMeshAgent agent);
            float dist = agent.remainingDistance;
            if (dist < closest)
            {
                closest = dist;
                target = t;
            }
        }
    }
    public Turrets TryBuild(Vector3 position)
    { 
        if (ResourceManager.Instance == null || !ResourceManager.Instance.TrySpendGold(goldCost))
            return null;
        GameObject instance = Instantiate(gameObject, position, Quaternion.identity);
        return instance.GetComponent<Turrets>() ;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;
        if (!targetEnemies.Contains(other.transform))
            targetEnemies.Add(other.transform);
        if (other.TryGetComponent<EnemyHealth>(out EnemyHealth eh))
        {
            if (!eh.turrets.Contains(this))
                eh.turrets.Add(this);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Enemy") && !targetEnemies.Contains(other.transform)) return;
        if (other.TryGetComponent<EnemyHealth>(out EnemyHealth eh))
        {
            if (eh.turrets.Contains(this))
                eh.turrets.Remove(this);
        }
        targetEnemies.Remove(other.transform);
        if (target == other.transform)
            target = null;
    }
}