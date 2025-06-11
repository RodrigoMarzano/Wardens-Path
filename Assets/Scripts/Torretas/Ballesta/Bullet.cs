using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    Rigidbody rb;
    public Transform target;
    public float bulletVelocity = 3;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        LookAtEnemy();
    }
    private void LookAtEnemy()
    {
        if(target!=null)
        {
            Vector3 direccion = new(target.position.x - rb.position.x, target.position.x - rb.position.x - target.lossyScale.y/2, target.position.z - rb.position.z);//new Vector3 (target.position.x - rb.position.x,0f, target.position.z - rb.position.z).normalized;
            rb.velocity = direccion*bulletVelocity;
            transform.LookAt(new Vector3(target.position.x,target.position.y + target.lossyScale.y, target.position.z));
        }
    }
}
