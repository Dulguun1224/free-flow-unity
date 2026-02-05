using System;
using UnityEngine;
using UnityEngine.UI;

// This class is responsible for generating the level selection buttons in the UI.
public class LevelSelectionUI : MonoBehaviour
{
    public LevelButton levelButtonPrefab;
    public Transform gridParent;

    public int size = 5;
    public float spacing = 4f;
    public int padding = 0;

    void Start()
    {
        GridManager gridManager = new GridManager();
        gridManager.CalculateGridLayout(size, spacing, padding, gridParent);
        GenerateButtons();
    }

    void GenerateButtons()
    {
        for (int i = 1; i <= size; i++)
        {
            LevelButton button = Instantiate(levelButtonPrefab, gridParent);
            button.Init(i);
        }
    }
}
