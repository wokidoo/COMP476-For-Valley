using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    public bool debug = false;
    public GameObject projectilePrefab;
    public float shootDelay = 3.0f;
    public float projectileSpeed = 80.0f;
    private AIAgent target;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(ShootDelay());
    }

    void FixedUpdate()
    {
        FindNextTarget();
        Vector3 direction = transform.forward;
        if (target != null)
        {
            direction = (target.transform.position - transform.position).normalized;
        }
        transform.rotation = Quaternion.LookRotation(direction);
        if (debug)
        {
            Debug.DrawLine(transform.position, transform.position+transform.forward,Color.blue,Time.deltaTime);
        }
    }

    void FindNextTarget()
    {
        AIAgent nextTarget = null;
        float bestDist = float.MaxValue;
        List<AIAgent> aIAgents = new List<AIAgent>(FindObjectsOfType<AIAgent>());
        foreach (AIAgent agent in aIAgents)
        {
            if(agent.currentState == AIAgent.AgentState.Cover)
                continue;
            float dist = (transform.position - agent.transform.position).magnitude;
            if (dist < bestDist)
            {
                bestDist = dist;
                nextTarget = agent;
            }
        }
        target = nextTarget;
    }

    void Shoot()
    {
        GameObject projectile = Instantiate(projectilePrefab,transform.position,transform.rotation);
        projectile.GetComponent<Projectile>().speed = projectileSpeed;
        Vector3 targetVelocity = target.GetComponent<Rigidbody>().velocity;
        Vector3 nextFramePos = target.transform.position+(targetVelocity*1.2f);
        Vector3 direction = (nextFramePos - transform.position).normalized;
        projectile.transform.rotation = Quaternion.LookRotation(direction);
        Debug.DrawLine(transform.position,nextFramePos,Color.gray,shootDelay);
    }

    IEnumerator ShootDelay()
    {
        yield return new WaitForSeconds(shootDelay);
        if (target != null)
        {
            Shoot();
        }
        else
        {
            FindNextTarget();
        }
        StartCoroutine(ShootDelay());
    }

}
