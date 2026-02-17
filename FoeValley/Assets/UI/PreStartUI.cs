using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PreStartUI : MonoBehaviour
{
    public GameManager gameManager;
    private UIDocument ui;
    private VisualElement root;
    private IntegerField coverCountField;
    // Start is called before the first frame update
    void Start()
    {
        ui = GetComponent<UIDocument>();
        root = ui.rootVisualElement;
        coverCountField = root.Q<IntegerField>("CoversLeftIntegerField");
    }

    // Update is called once per frame
    void Update()
    {
        coverCountField.value = (gameManager.maxCoverCount - gameManager.coverList.Count);
    }
}
