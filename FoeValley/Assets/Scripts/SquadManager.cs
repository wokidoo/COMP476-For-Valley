using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class SquadManager : MonoBehaviour
{

    public GameObject squadPrefab;
    public int maxSquadCount = 4;
    public float maxActivityWait = 5.0f;
    public List<AISquad> squads;
    public List<AISquad> squadPushQueue = new List<AISquad>();
    public UnityEvent gameOver;
    public UnityEvent<AIAgent> agentReachedDestination;
    private int squadsAdded = 0;
    private int phase = 0;
    bool _phaseQueued;
    private float activityTimer = 0.0f;

    void Start()
    {
        AddNewSquad();
        
    }

    void Update()
    {
        if(activityTimer > maxActivityWait)
        {
            PushNextSquad();
        }
        activityTimer += Time.deltaTime;
    }
    public int GetSquadsOnTheMoveCount()
    {
        int count = 0;
        foreach (AISquad squad in squads){
            if(!squad.AllAgentsAreInCover()){
                count++;
            }
        }
        return count;
    }
    public bool AllSquadsInCover()
    {
        foreach (AISquad squad in squads){
            if(!squad.AllAgentsAreInCover()){
                return false;
            }
        }
        return true;
    }
    void AddNewSquad()
    {
        if (maxSquadCount > squadsAdded && GetSquadsOnTheMoveCount() < 1){
            AISquad newSquad = Instantiate(squadPrefab,transform).GetComponent<AISquad>();
            squads.Add(newSquad);
            newSquad.m_allAgentsInCover.AddListener(OnAllAgentsInSquadInCover);
            newSquad.m_allAgentsLeaveCover.AddListener(OnAllAgentsInSquadMove);
            newSquad.m_allSquadGone.AddListener(OnAllSquadGone);
            newSquad.m_agentDied.AddListener(OnAgentDied);
            newSquad.m_agentReachedDestination.AddListener(OnAgentReachedDestination);
            squadsAdded++;
            activityTimer = 0.0f;
        }
    }

    void PushNextSquad()
    {
        if(squads.Count == 0)
            return;
        if((squadPushQueue.Count > 0 && GetSquadsOnTheMoveCount() <= 2) || GetSquadsOnTheMoveCount() == 0)
        {
            AISquad squad = squadPushQueue.First();
            if(!squads.Contains(squad))
                return;
            squad.SquadPushForward();
            squadPushQueue.Remove(squad);
            activityTimer = 0.0f;
        }
    }
    void ExecuteNextPhase()
    {
        if (_phaseQueued) 
            return;
        _phaseQueued = true;
        StartCoroutine(ExecuteNextPhaseNextFrame());
    }
    IEnumerator ExecuteNextPhaseNextFrame()
    {
        phase++;
        yield return null;              // wait a frame so agents can actually change state
        _phaseQueued = false;

        if (squads.Count == 0)
        {
            gameOver.Invoke();
            yield break;
        }

        AddNewSquad();
        PushNextSquad();
    }
    void OnAllAgentsInSquadInCover(AISquad squad){
        squadPushQueue.Add(squad);
        PushNextSquad();
        AddNewSquad();
        ExecuteNextPhase();
    }
    void OnAllAgentsInSquadMove(AISquad squad)
    {
        //ExecuteNextPhase();
    }
    void OnAllSquadGone(AISquad squad)
    {   
        if (squads.Contains(squad))
            squads.Remove(squad);
        if (squadPushQueue.Contains(squad))
            squadPushQueue.Remove(squad);
        ExecuteNextPhase();
    }
    void OnAgentDied(AISquad squad)
    {
        if(squad.agentCount == 0){
            Debug.Log("No more agent left! Destroying squad object");
            if(squads.Contains(squad))
                squads.Remove(squad);
            if (squadPushQueue.Contains(squad))
                squadPushQueue.Remove(squad);
            ExecuteNextPhase();
        }else if (squad.AllAgentsAreInCover())
        {
            squadPushQueue.Add(squad);
            ExecuteNextPhase();
        }
    }
    private void OnAgentReachedDestination(AIAgent agent)
    {
        agentReachedDestination.Invoke(agent);
        ExecuteNextPhase();
    }
}
