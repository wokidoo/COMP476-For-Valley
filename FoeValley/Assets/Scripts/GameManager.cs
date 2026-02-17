using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public int points = 0;
    public GameObject squadManager;
    public Camera cam;
    public int maxCoverCount = 12;
    public GameObject coverPrefab;

    public List<GameObject> coverList = new List<GameObject>();
    public bool gameStarted = false;

    private GameObject preGameStartUIObject;
    private GameObject inGameUIObject;
    private GameObject gameOverUIObject;

    public float camMoveSpeed = 15f;
    public float camZoomSpeed = 200f;
    public float camMinY = 5f;
    public float camMaxY = 40f;
    public float camDragSpeed = 0.02f;

    private Vector3 lastMousePos;

    // Start is called before the first frame update
    void Start()
    {
        points = 0;
        cam = Camera.main;
        squadManager.GetComponent<SquadManager>().gameOver.AddListener(OnGameOver);
        squadManager.GetComponent<SquadManager>().agentReachedDestination.AddListener(OnAgentReachedDestination);
        preGameStartUIObject = GetComponentInChildren<PreStartUI>().gameObject;
        inGameUIObject = GetComponentInChildren<InGameUI>().gameObject;
        inGameUIObject.SetActive(false);
        gameOverUIObject = GetComponentInChildren<GameOverUI>().gameObject;
        gameOverUIObject.SetActive(false);
    }

    void Update()
    {
        MoveCamera();

        if (Input.GetMouseButtonDown(0) && !gameStarted)
        {
            //Place dynamic cover
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if(Physics.Raycast(ray,out hit, float.MaxValue))
            {
                if(hit.collider.gameObject.layer == LayerMask.NameToLayer("Floor"))
                {
                    PlaceCover(hit.point);
                }
            }
        }else if( Input.GetMouseButtonDown(1) && !gameStarted)
        {
            //Remove dynamic cover
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            LayerMask coverMask = LayerMask.GetMask("Obstacle");
            if(Physics.Raycast(ray,out hit, 100,coverMask))
            {
                Cover coverFound = hit.collider.gameObject.GetComponent<Cover>();
                if (coverFound != null)
                {
                    RemoveCover(coverFound);
                }
            }

        }
    }
    void PlaceCover(Vector3 postion)
    {
        GameObject newCover = Instantiate(coverPrefab,transform);
        newCover.transform.position = postion;
        // newCover.transform.Translate(0.0f,0.5f,0.0f);
        coverList.Add(newCover);
        if(coverList.Count >= maxCoverCount)
        {
            StartGame();
        }
    }

    void RemoveCover(Cover cover)
    {
        if (coverList.Contains(cover.gameObject))
        {
            coverList.Remove(cover.gameObject);
            Destroy(cover.gameObject);
        }
    }
    void StartGame()
    {
        gameStarted = true;
        squadManager.gameObject.SetActive(true);
        preGameStartUIObject.SetActive(false);
        inGameUIObject.SetActive(true);
    }
    public int GetLivingAgentCount()
    {
        int count = 0;
        foreach(AISquad squad in squadManager.GetComponent<SquadManager>().squads)
        {
            count += squad.agents.Count;
        }
        return count;
    }

    void MoveCamera()
    {
        // Keyboard pan (WASD / arrows)
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        bool pivotLeft = Input.GetKey(KeyCode.Q);
        bool pivotRight = Input.GetKey(KeyCode.E);
        Vector3 right = cam.transform.right;
        Vector3 forwardXZ = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;
        Vector3 move = (right * h + forwardXZ * v).normalized * camMoveSpeed * Time.deltaTime;
        cam.transform.position += move;
        //Pivot with 'e' and 'q'
        if (pivotLeft &&  !pivotRight)
        {
            cam.transform.Rotate(0.0f,-camMoveSpeed*Time.deltaTime,0.0f,Space.World);
        }else if (pivotRight && !pivotLeft)
        {
            cam.transform.Rotate(0.0f,camMoveSpeed*Time.deltaTime,0.0f,Space.World);   
        }
        // Go up and down with 'left-shift' and 'space'
        bool elevate = Input.GetKey(KeyCode.Space);
        bool descend = Input.GetKey(KeyCode.LeftShift);
        if (elevate && !descend)
        {
            Vector3 elevateVector = new Vector3(0f, camMoveSpeed * Time.deltaTime,0f);
            cam.transform.Translate(elevateVector,Space.World);
        }else if(descend && !elevate)
        {
            Vector3 descendVector = new Vector3(0f, -camMoveSpeed * Time.deltaTime,0f);
            cam.transform.Translate(descendVector,Space.World);
        }
    }
    void OnAgentReachedDestination(AIAgent agent)
    {
        points++;
    }

    void OnGameOver()
    {
        inGameUIObject.SetActive(false);
        gameOverUIObject.SetActive(true);
    }
}
