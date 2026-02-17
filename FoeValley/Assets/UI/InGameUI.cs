using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class InGameUI : MonoBehaviour
{
    public GameManager gameManager;
    IntegerField scoreField;
    IntegerField agentAliveField;
    void Start()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        scoreField = root.Q<IntegerField>("ScoreField");
        agentAliveField = root.Q<IntegerField>("AgentLivingField");   
    }

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        scoreField = root.Q<IntegerField>("ScoreField");
        agentAliveField = root.Q<IntegerField>("AgentLivingField");
    }

    // Update is called once per frame
    void Update()
    {
        scoreField.value = gameManager.points;
        agentAliveField.value = gameManager.GetLivingAgentCount();
    }
}
