using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Cover : MonoBehaviour
{
    public AIAgent agentInCover;
    private GameObject meshGameObject;

    void Start()
    {
        meshGameObject = gameObject.GetComponentInChildren<MeshFilter>().gameObject;
        float randomAngle = Random.Range(0, 360);
        meshGameObject.transform.Rotate(0.0f,randomAngle,0.0f);
    }
    public bool TakeCover(AIAgent agent)
    {
        if (agentInCover != null) return false;

        agentInCover = agent;
        agentInCover.nextCover = this;
        agentInCover.target = transform.position;
        return true;
    }

    public void ReleaseCover()
    {
        if (agentInCover == null) return;

        agentInCover.nextCover = null;
        agentInCover = null;
    }

    public Vector3 GetCoverPosition(AIAgent agent,Vector3 threatPosition)
    {
        float radius = GetComponentInChildren<CapsuleCollider>().radius;
        Vector3 threatDirection = (transform.position - threatPosition).normalized;
        threatDirection.y = 0.0f;
        Vector3 coverPosition = transform.position + threatDirection*(radius+1.0f);
        return coverPosition;
    }

    public bool IsBeingUsed()
    {
        return agentInCover != null;
    }
}

