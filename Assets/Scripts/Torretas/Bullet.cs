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
        if(target!=null)
        {
            Vector3 direccion = new Vector3 (target.position.x - rb.position.x,0f, target.position.z - rb.position.z).normalized;
            rb.velocity = direccion*bulletVelocity;
            transform.LookAt(target);
        }
    }
}
