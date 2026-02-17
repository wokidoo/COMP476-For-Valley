using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameOverUI : MonoBehaviour
{
    public GameManager gameManager;
    IntegerField scoreField;
    Button restartButton;
    void Start()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        scoreField = root.Q<IntegerField>("ScoreField");
        restartButton = root.Q<Button>("RestartButton");   
    }

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        scoreField = root.Q<IntegerField>("ScoreField");
        scoreField.value = gameManager.points;
        restartButton = root.Q<Button>("RestartButton");
        restartButton.clicked += RestartGame;
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);   
    }
}
