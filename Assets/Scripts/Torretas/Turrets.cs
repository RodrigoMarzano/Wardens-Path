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
    public GameObject projectilePrefab;
    public Transform shootPoint;

    [Header("Attributes")]
    [SerializeField] protected int damage;
    [SerializeField] protected float projectileVelocity = 5f;
    [SerializeField] protected float timeBetweenShots = 1.5f;

    [HideInInspector] public List<Transform> nonShootableTargets;
    [HideInInspector] public RemoveEnemy enemyDeath = new();

    [SerializeField] private GameObject rangeVisualizer;
    [SerializeField] private bool showRange;

    [Header("Cost")]
    [SerializeField] private int goldCost = 50;
    public int GoldCost => goldCost;

    protected float lastShotTime = -Mathf.Infinity;
    protected bool isShooting = false;
    protected Transform target;
    
    private List<Transform> targetEnemies = new();

    private void Start()
    {
        enemyDeath.AddListener((Transform tf) => targetEnemies.Remove(tf));
    }
    private void Update()
    {
        if (rangeVisualizer != null)
            rangeVisualizer.SetActive(showRange);

        targetEnemies.RemoveAll(te => te == null);
        if (isShooting || targetEnemies.Count == 0) return;
        SelectTarget(targetEnemies);
        ShootTarget();
    }
    private void ShootTarget()
    {
        Vector3 directionToTarget = (target.position - transform.position).normalized;
        directionToTarget.y = 0f;
        Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);
        if (Time.time >= lastShotTime + timeBetweenShots)
            ShootRoutine();
    }
    protected virtual void ShootRoutine() { }
    private void SelectTarget(List<Transform> tl) // tl: transform list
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
    public bool TryBuild(Vector3 position)
    { 
        if (ResourceManager.Instance == null)
            return false;
        if (!ResourceManager.Instance.TrySpendGold(goldCost))
        {
            return false;
        }
        Instantiate(gameObject, position, Quaternion.identity);
        return true;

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