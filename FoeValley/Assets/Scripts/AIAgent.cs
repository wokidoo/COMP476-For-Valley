using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

public class AIAgent : MonoBehaviour
{
    public enum AgentState
    {
        Movement,
        Cover
    }
    public bool debug = true;
    public float moveForwardWeight = 20.0f;
    public float raycastAngle = 30.0f;
    public float raycastLength = 3.0f;
    public float lookAtWeight = 4.0f;
    public float obstacleRadius = 4.0f;
    public float obstacelLookAwayWeight = 1.0f;

    public Vector3 target;
    public Vector3 finalTarget;

    [NonSerialized]
    public Vector3 movement = Vector3.zero;
    public Vector3 direction = Vector3.zero;
    public bool readyToMoveForward = false;
    [SerializeField]
    public List<Cover> coverList;
    private Rigidbody rb;
    private GameObject threat;
    public Cover nextCover;
    private AgentState _currentState;
    public AgentState currentState
    {
        get { return _currentState; }
        set {
            if (_currentState == value) 
                return;
            _currentState = value;
            switch (_currentState)
            {
                case AgentState.Movement:
                    m_agentLeftCover.Invoke(this);
                    _update_action = MovementUpdate;
                    readyToMoveForward = false;
                    break;
                case AgentState.Cover:
                    m_agentEnteredCover.Invoke(this);
                    _update_action = CoverUpdate;
                    break;
            }
        }
    }
    
    private Action _update_action;

    #region Events
    public UnityEvent<AIAgent> m_agentDied;
    public UnityEvent <AIAgent> m_agentReachedFinalDestination;
    public UnityEvent <AIAgent> m_agentEnteredCover;
    public UnityEvent <AIAgent> m_agentLeftCover;
    #endregion

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        _update_action = MovementUpdate;
        target = transform.position;
        InitFinalTarget();
        InitThreat();
        InitCoverList();
        StartCoroutine(SetNextTarget());
    }

    // Update is called once per physics frame
    void FixedUpdate()
    {
        movement = Vector3.zero;
        // Call the currently assigned update function depending on state
        _update_action.Invoke();      
        // Apply movement through Rigidbody as force, preserving gravity on Y axis
        rb.AddForce(movement,ForceMode.Acceleration);
        
        if (debug){
            // Render forward direction debug line
            Debug.DrawLine(transform.position,transform.position+transform.forward,Color.blue,Time.deltaTime);
        }
        // Reset movement to zero 
        // Set current direction to forward after modification
        if (nextCover != null && currentState == AgentState.Movement)
        {
            if (Vector3.Distance(transform.position, target) <= 1.0f)
                TransitionToCoverState();
        }
        direction = Vector3.zero;

    }
    void StayAwayObstacles()
    {
        int obstacleMask = LayerMask.GetMask("Obstacle");
        int combinedMask = LayerMask.GetMask("Obstacle","Agent");

        Collider[] colliders = Physics.OverlapSphere(transform.position,obstacleRadius,combinedMask,QueryTriggerInteraction.Collide);

        foreach (Collider collider in colliders)
        {
            Vector3 collisionPoint = collider.ClosestPoint(transform.position);
            float dist = Vector3.Distance(collisionPoint,this.transform.position);
            // When reaching destiantion
            if (collider.gameObject.CompareTag("FinalDestination") && dist < 2.0f)
            {
                m_agentReachedFinalDestination.Invoke(this);
                Destroy(this.gameObject);
            }
            if (collider.attachedRigidbody == rb){
                continue;
            }
            
            float normalized = Mathf.Clamp01(dist / obstacleRadius);
            float t = 1.1f - normalized;
            t = Mathf.Pow(t, 4f);
            
            if (normalized > 0.5f){
                AIBehaviour.ReflectAway(this,collisionPoint,obstacelLookAwayWeight*t,debug);
            }
            else{
                AIBehaviour.LookAway(this,collisionPoint,obstacelLookAwayWeight*t,debug);
            }
            // If Agent is stuck on cover, dramatic look away
            if (dist < 0.1f && !collider.CompareTag("Agent"))
            {
                AIBehaviour.LookAway(this, collisionPoint,obstacelLookAwayWeight*3.0f,debug);
            }
        }
    }

    #region Init Methods
    void InitThreat(){
        threat = FindFirstObjectByType<Enemy>().gameObject;
    }
    void InitCoverList()
    {
        coverList = new List<Cover>(FindObjectsOfType<Cover>());
    }

    void InitFinalTarget(){
        finalTarget = GameObject.Find("FinalDestination").transform.position;
    }
    #endregion
    #region Helper Methods
    public void TransitionToMovementState(){
        if (nextCover != null)
                nextCover.ReleaseCover();
        StartCoroutine(SetNextTarget());
        currentState = AgentState.Movement;
    }
    public void TransitionToCoverState(){
        currentState = AgentState.Cover;
    }

    public void SetSquadColor(Color color)
    {
        SpriteRenderer sprite = GetComponentInChildren<SpriteRenderer>();
        if (sprite != null)
        {
            sprite.color = color;
        }
    }

    IEnumerator FindNextTarget()
    {
        Cover selectedCover = null;
        float agentToFinal = Vector3.Distance(transform.position, finalTarget);
        float minProgress = 2.0f;
        
        while (selectedCover == null && coverList.Count > 0)
        {
            Cover best = null;
            float bestCoverToAgent = float.PositiveInfinity;
            float bestCoverToFinal = float.PositiveInfinity; // tie-break
            float bestTotal = float.PositiveInfinity;        // optional tie-break

            foreach (Cover cover in coverList)
            {
                if (cover.IsBeingUsed())
                    continue;

                float coverToAgent = Vector3.Distance(transform.position, cover.transform.position);
                float coverToFinal = Vector3.Distance(cover.transform.position, finalTarget);

                // MUST make progress toward final target
                if (coverToFinal >= agentToFinal)
                    continue;

                // Progress must be at least larger htan minProgress to be valid cover
                if ((agentToFinal - coverToFinal) < minProgress)
                    continue;

                float total = coverToAgent + coverToFinal;

                // Primary: smallest distance from agent
                // Tie-break 1: closer to final
                // Tie-break 2: smaller total
                bool isBetter =
                    (coverToAgent < bestCoverToAgent) ||
                    (Mathf.Approximately(coverToAgent, bestCoverToAgent) && coverToFinal < bestCoverToFinal) ||
                    (Mathf.Approximately(coverToAgent, bestCoverToAgent) && Mathf.Approximately(coverToFinal, bestCoverToFinal) && coverToAgent < bestCoverToAgent);

                if (isBetter)
                {
                    best = cover;
                    bestCoverToAgent = coverToAgent;
                    bestCoverToFinal = coverToFinal;
                    bestTotal = total;
                }
            }
            selectedCover = best;

            // If no valid cover found in this iteration, break and go to finalTarget
            if (selectedCover == null)
            {
                if (nextCover != null){
                    nextCover.ReleaseCover();
                }
                break;
            }

            // Try to acquire the cover; if acquisition fails (race), remove and retry
            bool acquired = selectedCover.TakeCover(this);
            if (!acquired)
            {
                coverList.Remove(selectedCover);
                selectedCover = null;
                yield return null;
                continue;
            }

            coverList.Remove(selectedCover);
        }
    }
    IEnumerator SetNextTarget()
    {
        // Start searching for the next free cover and wait for it to complete
        yield return StartCoroutine(FindNextTarget());
        // Use the result from FindNextTarget
        if (nextCover != null)
        {
            target = nextCover.GetCoverPosition(this,threat.transform.position);
        }
        else
        {
            target = finalTarget;
        }
    }
    #endregion
    #region State Updates
    // Update called when agent is in 'Movement' state
    void MovementUpdate()
    {   
        AIBehaviour.LookAt(this,target,lookAtWeight,debug);
        AIBehaviour.MoveForward(this,moveForwardWeight,debug);
        AIBehaviour.StayAwayNear(this,target,0.5f,lookAtWeight);
        StayAwayObstacles();
        direction.y = 0f;
        // Apply total direction shift
        rb.MoveRotation(Quaternion.LookRotation(direction));
    }

    // Update called when agent is in 'Cover' state
    void CoverUpdate()
    {
        AIBehaviour.MoveToPosition(this,target,moveForwardWeight,debug);
        AIBehaviour.LookAway(this,nextCover.transform.position,lookAtWeight,debug);
        direction.y = 0f;
        rb.MoveRotation(Quaternion.LookRotation(direction));
        //Move to next cover/target
        if (readyToMoveForward){
            TransitionToMovementState();
        }
    }
    #endregion
    #region  Event Methods
    void OnDestroy(){
        m_agentDied.Invoke(this);
        if (nextCover != null){
            nextCover.ReleaseCover();
        }
    }
    #endregion
}
