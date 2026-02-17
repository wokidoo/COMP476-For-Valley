using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Rigidbody rb;
    public float speed = 20.0f;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        rb.AddForce(transform.forward*speed*Time.fixedDeltaTime,ForceMode.VelocityChange);
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<AIAgent>())
        {
            Destroy(collision.gameObject);
        }
        Destroy(gameObject);
    }
}
