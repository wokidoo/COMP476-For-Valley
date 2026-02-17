using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AIBehaviour
{
    public static void ReflectAway(AIAgent agent, Vector3 target, float weight =1.0f,bool debug = false)
    {
        Vector3 tangent = (agent.transform.position - target).normalized;
        Vector3 reflected = Vector3.Reflect(tangent,agent.transform.forward);
        agent.direction += reflected * weight *Time.fixedDeltaTime;
        if (debug)
        {
            Debug.DrawLine(agent.transform.position,agent.transform.position+(reflected*weight),Color.green,Time.fixedDeltaTime);
        }
    }
    public static void LookAt(AIAgent agent,Vector3 target, float weight = 1.0f, bool debug = false)
    {
        Vector3 newDirection = (target - agent.transform.position).normalized;
        // agent.direction = Vector3.RotateTowards(agent.direction,newDirection,weight*Time.fixedDeltaTime,0.0f);
        agent.direction += newDirection * weight * Time.fixedDeltaTime;
        if(debug){
            Debug.DrawLine(agent.transform.position, agent.transform.position + (newDirection.normalized*weight), Color.green, Time.deltaTime);
        }
    }

    public static void LookInDirection(AIAgent agent, Vector3 direction, float weight = 1.0f,bool debug = false)
    {
        // agent.direction = Vector3.RotateTowards(agent.direction,direction.normalized,weight*Time.fixedDeltaTime,0.0f);
        agent.direction += direction.normalized * weight * Time.fixedDeltaTime;
        if(debug){
            Debug.DrawLine(agent.transform.position, agent.transform.position + (direction.normalized*weight), Color.green, Time.deltaTime);
        }
    }

    public static void LookAway(AIAgent agent,Vector3 target, float weight = 1.0f, bool debug = false)
    {
        Vector3 newDirection = (agent.transform.position - target).normalized;
        float angleDiff = Vector3.Angle(agent.transform.forward,newDirection) * Mathf.Deg2Rad* 0.5f;
        // agent.direction = Vector3.RotateTowards(agent.direction,newDirection,weight*Time.fixedDeltaTime,0.0f);
        agent.direction += newDirection * weight * Time.fixedDeltaTime;
        if(debug){
            Debug.DrawLine(agent.transform.position, agent.transform.position + (newDirection*weight), Color.green, Time.deltaTime);
        }
    }

    public static void LookAwayNear(AIAgent agent,Vector3 target, float radius, float weight = 1.0f, bool debug = false)
    {
        Vector3 direction = (agent.transform.position - target);
        float distance = Mathf.Max(direction.magnitude,Mathf.Epsilon);
        if (distance > radius)
        {
            return;
        }
        direction = direction.normalized;
        float angleDiff = Vector3.Angle(agent.transform.forward,direction) * Mathf.Deg2Rad * 0.5f;
        agent.direction = Vector3.RotateTowards(agent.direction,direction ,weight*Time.fixedDeltaTime*(radius/distance),0.0f);
        if(debug){
            Debug.DrawLine(agent.transform.position, agent.transform.position + (direction*weight), Color.green, Time.deltaTime);
        }
    }

    public static void LookPerpendicular(AIAgent agent,Vector3 target,float weight = 1.0f, bool debug = false)
    {
        Vector3 direction = (agent.transform.position - target).normalized;
        Vector3 targetDirection = Vector3.Cross(direction,Vector3.up).normalized;
        agent.direction = Vector3.RotateTowards(agent.transform.forward,targetDirection,weight*Time.deltaTime,0.0f);
        if(debug){
            Debug.DrawLine(agent.transform.position, agent.transform.position + (targetDirection*weight), Color.green, Time.deltaTime);
        }
    }

    public static void LookPerpendicularNear(AIAgent agent,Vector3 target,float radius,float weight = 1.0f, bool debug = false)
    {
        Vector3 direction = (agent.transform.position - target);
        float distance = Mathf.Max(direction.magnitude,Mathf.Epsilon);
        if(distance > radius)
        {
            return;
        }
        
        direction = direction.normalized;
        Vector3 targetDirection = Vector3.Cross(direction,Vector3.up);
        agent.direction = Vector3.RotateTowards(agent.direction,targetDirection,weight*Time.deltaTime*(radius/distance),0.0f);
        if(debug){
            Debug.DrawLine(agent.transform.position, agent.transform.position + (targetDirection*weight), Color.green, Time.deltaTime);
        }
    }
    public static void MoveForward(AIAgent agent,float weight = 1.0f,bool debug = false){
        Vector3 direction = agent.transform.forward.normalized;
        agent.movement += direction*weight;
        if(debug){
            Debug.DrawLine(agent.transform.position, agent.transform.position + (direction*weight), Color.red, Time.deltaTime);
        }
    }

    public static void MoveToPosition(AIAgent agent,Vector3 target, float weight =1.0f,bool debug = false){
        Vector3 direction = (target - agent.transform.position).normalized;
        agent.movement += direction*weight;
        if(debug){
            Debug.DrawLine(agent.transform.position, agent.transform.position + (direction*weight), Color.red, Time.deltaTime);
        }
    }

    public static void StrafeAway(AIAgent agent,Vector3 target, float weight=1.0f,bool debug = false){
        Vector3 newDirection = (agent.transform.position - target).normalized;
        newDirection = Vector3.Project(newDirection, agent.transform.right);
        agent.movement += newDirection*weight;
        if(debug){
            Debug.DrawLine(agent.transform.position, agent.transform.position + (newDirection*weight), Color.red, Time.deltaTime);
        }
    }
    public static void StrafeAwayNear(AIAgent agent,Vector3 target,float radius, float weight=1.0f,bool debug = false){    
        Vector3 direction = (agent.transform.position - target).normalized;
        float distance = Mathf.Max(direction.magnitude,Mathf.Epsilon);
        if(distance > radius)
        {
            return;
        }
        direction = Vector3.Project(direction, agent.transform.right);
        agent.movement += direction*weight*(radius/distance);
        if(debug){
            Debug.DrawLine(agent.transform.position, agent.transform.position + (direction*weight), Color.red, Time.deltaTime);
        }
    }

    public static void StayAway(AIAgent agent,Vector3 target,float weight = 1.0f,bool debug = false){
        Vector3 direction = (agent.transform.position - target).normalized;
        agent.movement += direction*weight;

        if(debug){
            Debug.DrawLine(agent.transform.position, agent.transform.position + (direction*weight), Color.red, Time.deltaTime);
        }
    }
    public static void StayAwayNear(AIAgent agent,Vector3 target, float radius,float weight = 1.0f,bool debug = false){
        Vector3 direction = agent.transform.position - target;
        float distance = Mathf.Max(direction.magnitude,Mathf.Epsilon);
        direction = direction.normalized;
        if (distance > radius)
            return;
        agent.movement += direction*weight*(radius/distance);

        if(debug){
            Debug.DrawLine(agent.transform.position, agent.transform.position + (direction*weight), Color.red, Time.deltaTime);
        }
    }
    

}
