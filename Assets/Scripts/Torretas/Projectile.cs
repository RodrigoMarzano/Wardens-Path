using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using static UnityEngine.GraphicsBuffer;

public abstract class Projectile : MonoBehaviour
{
    public int damage;
    private void Start()
    {
        Destroy(gameObject,10f);
    }
    public virtual void Initialize(int dmg)
    {
        damage = dmg;
    }
}