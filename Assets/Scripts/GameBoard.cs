using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

public class GameBoard : MonoBehaviour
{
    public GameObject cellPrefab;
    public Transform gridParent;

    public int size = 5;
    public float spacing = 4f;
    public int padding = 4;

    public GameObject dotPrefab;
    public LevelData currentLevel;

    public Cell[,] grid;

    public GameObject pathLinePrefab; // LineRenderer prefab
    public Transform pathsParent;

    private LineRenderer currentLine;
    private Color currentColor;
    private List<Cell> currentPath = new List<Cell>();
    private bool isDragging = false;

    private Dictionary<Color, LineRenderer> activeLines = new Dictionary<Color, LineRenderer>();

    void Start()
    {
        SpawnGrid();
        SpawnDots();
        
    }

    void SpawnGrid()
    {
        GridManager gridManager = new GridManager();
        gridManager.CalculateGridLayout(size, spacing, padding, gridParent);

        grid = new Cell[size, size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                GameObject cellObj = Instantiate(cellPrefab, gridParent);
                Cell cell = cellObj.GetComponent<Cell>();

                cell.gridPos = new Vector2Int(x, y);
                grid[x, y] = cell;
            }
        }
    }

    void SpawnDots()
    {
        foreach (var pair in currentLevel.dotPairs)
        {
            SpawnDot(pair.start, pair.color);
            SpawnDot(pair.end, pair.color);
        }
    }

    void SpawnDot(Vector2Int pos, Color color)
    {
        Cell cell = grid[pos.x, pos.y];

        GameObject dot = Instantiate(dotPrefab, cell.transform);
        dot.GetComponent<Image>().color = color;

        // Assign Dot script properties
        Dot dotScript = dot.GetComponent<Dot>();
        dotScript.parentCell = cell;
        dotScript.dotColor = color;
    }

    public void StartPath(Cell startCell, Color color)
    {
        currentPath.Clear();
        currentPath.Add(startCell);
        currentColor = color;
        isDragging = true;

        // Create LineRenderer
        GameObject pathObj = Instantiate(pathLinePrefab, pathsParent);
        currentLine = pathObj.GetComponent<LineRenderer>();
        currentLine.positionCount = 1;
        currentLine.SetPosition(0, startCell.transform.position);
        currentLine.startColor = color;
        currentLine.endColor = color;

        // If a path already exists for this color, remove it
        if (activeLines.ContainsKey(color))
        {
            Destroy(activeLines[color].gameObject);
            activeLines.Remove(color);
        }

        activeLines[color] = currentLine;
    }

    void Update()
    {
        if (isDragging)
        {
            DragPath();
        }
    }

    void DragPath()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        foreach (Cell cell in grid)
        {
            if (cell.ContainsPoint(mousePos) && !currentPath.Contains(cell))
            {
                // Overlap removal: clear other paths if needed
                if (cell.currentColor != Color.clear && cell.currentColor != currentColor)
                {
                    RemovePath(cell.currentColor);
                }

                // Add cell to current path
                currentPath.Add(cell);
                cell.SetColor(currentColor);

                // Update LineRenderer
                currentLine.positionCount = currentPath.Count;
                currentLine.SetPosition(currentPath.Count - 1, cell.transform.position);
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            EndPath();
        }
    }

    void EndPath()
    {
        isDragging = false;

        // Optional: check if the path ends on the correct target dot
        Cell lastCell = currentPath[currentPath.Count - 1];
        // You can add your logic here to verify completion
    }

    void RemovePath(Color colorToRemove)
    {
        // Remove LineRenderer
        if (activeLines.ContainsKey(colorToRemove))
        {
            Destroy(activeLines[colorToRemove].gameObject);
            activeLines.Remove(colorToRemove);
        }

        // Clear cells
        foreach (Cell cell in grid)
        {
            if (cell.currentColor == colorToRemove)
                cell.SetColor(Color.clear);
        }
    }

}
