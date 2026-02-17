using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SearchService; // if you truly need it
#endif
using UnityEngine;
using UnityEngine.Events;

public class AISquad : MonoBehaviour
{
    public float squadRadius = 5.0f;
    public float groupWeight = 10.0f;
    public float squadInfluenceOffNearTarget = 2.0f;
    public GameObject agentPrefab;
    public int agentCount = 6;
    public Color squadColor;
    public UnityEvent<AISquad> m_allAgentsInCover;
    public UnityEvent<AISquad> m_allAgentsLeaveCover;
    public UnityEvent<AISquad> m_allSquadGone;
    public UnityEvent<AISquad> m_agentDied;
    public UnityEvent<AIAgent> m_agentReachedDestination;
    public List<AIAgent> agents= new List<AIAgent>();
    Queue<Vector3> spawnLocations = new Queue<Vector3>();
    int _agentsLeftCoverThisPush = 0;
    bool _pushInProgress = false;

    // Start is called before the first frame update
    void Start()
    {
        float angleDiff = 360.0f/agentCount;
        Vector3 startPos = Vector3.forward;
        for (int i = 0; i < agentCount; i++)
        {   
            spawnLocations.Enqueue(Quaternion.AngleAxis(angleDiff*i,Vector3.up)*startPos);
        }
        for (int i = 0;i<agentCount;i++)
        {
            AIAgent newAgent = Instantiate(agentPrefab,transform).GetComponent<AIAgent>();
            agents.Add(newAgent);
            AttachAgentListeners(newAgent);
            newAgent.SetSquadColor(squadColor);
            newAgent.transform.position = transform.position+spawnLocations.Dequeue();
        }
    }

    void FixedUpdate()
{
    Vector3 squadCenter = GetSquadCenter();

    foreach (AIAgent agent in agents)
    {
        float centerToTarget = (agent.target - squadCenter).magnitude;
        float agentToTarget  = (agent.target - agent.transform.position).magnitude;

        // If target is outside formation radius, let agents that are already "ahead" ignore cohesion
        if (centerToTarget > squadRadius && agentToTarget < centerToTarget)
            continue;
        if (agentToTarget < 0.25f)
            continue;

        // Distance-from-center factor (0..1)
        float centerFactor = Mathf.Clamp01(GetAgentDistanceFromSquadCenter(agent) / squadRadius);

        // Fade squad influence OUT as we approach the target (1 far away -> 0 near target)
        float targetFactor = Mathf.Clamp01(agentToTarget / squadInfluenceOffNearTarget);
        targetFactor = targetFactor * targetFactor; // quadratic feels nice

        float weight = groupWeight * centerFactor * targetFactor;
        // weight = Mathf.Max(weight, 1.0f); // optional

        AIBehaviour.LookAt(agent, squadCenter, weight, agent.debug);
    }
}


    public Vector3 GetSquadCenter()
    {
        Vector3 vectorSum = Vector3.zero;
        foreach(AIAgent agent in agents)
        {   
            vectorSum += agent.transform.position;
        }
        return vectorSum / agents.Count;
    }

    public float GetAgentDistanceFromSquadCenter(AIAgent agent)
    {
        return Vector3.Distance(agent.transform.position, GetSquadCenter());
    }

    public bool AllAgentsAreInCover()
    {
        // If no agents exist yet, the squad is not "in cover"
        if (agents == null || agents.Count == 0)
            return false;

        foreach (AIAgent agent in agents)
        {
            if (agent == null) continue; // safety
            if (agent.currentState != AIAgent.AgentState.Cover)
                return false;
        }
        return true;
    }

    public void SquadPushForward()
    {
        _pushInProgress = true;
        _agentsLeftCoverThisPush = 0;
        foreach (AIAgent agent in agents){
            agent.readyToMoveForward = true;
        }
    }

    private void UpdateSquadCoverList()
    {
        foreach(AIAgent agent in agents)
        {
            Cover agentCover = agent.nextCover;
            foreach(AIAgent otherAgent in agents)
            {
                otherAgent.coverList.Remove(agentCover);
            }
        }
    }

    private void AttachAgentListeners(AIAgent agent)
    {
        agent.m_agentDied.AddListener(OnAgentDeath);
        agent.m_agentEnteredCover.AddListener(OnAgentEnterCover);
        agent.m_agentLeftCover.AddListener(OnAgentLeftCover);
        agent.m_agentReachedFinalDestination.AddListener(OnAgentReachedDestination);
    }

    private void RemoveAgentListeners(AIAgent agent)
    {
        agent.m_agentDied.RemoveListener(OnAgentDeath);
        agent.m_agentEnteredCover.RemoveListener(OnAgentEnterCover);
        agent.m_agentLeftCover.RemoveListener(OnAgentLeftCover);
    }

    private void OnAgentEnterCover(AIAgent agent)
    {
        Debug.Log("Agent Entering cover");
        if (AllAgentsAreInCover()){
            Debug.LogWarning("All agents are in cover");
            UpdateSquadCoverList();
            m_allAgentsInCover.Invoke(this);
        }
    }

    private void OnAgentLeftCover(AIAgent agent)
    {
        if (!_pushInProgress) return;

        _agentsLeftCoverThisPush++;
        if (_agentsLeftCoverThisPush >= agents.Count)
        {
            _pushInProgress = false;
            m_allAgentsLeaveCover.Invoke(this); // now it's true: all left cover
        }
    }

    private void OnAgentDeath(AIAgent agent)
    {
        RemoveAgentListeners(agent);
        agents.Remove(agent);
        m_agentDied.Invoke(this);
        if (agents.Count == 0)
        {
            m_allSquadGone.Invoke(this);
        }
    }

    private void OnAgentReachedDestination(AIAgent agent)
    {
        m_agentReachedDestination.Invoke(agent);
    }

    
}
