using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using static UnityEngine.GraphicsBuffer;

public abstract class Projectile : MonoBehaviour
{
    public float damage;
    private void Start()
    {
        Destroy(gameObject,10f);
    }
    public void Initialize(float dmg)
    {
        damage = dmg;
    }
}