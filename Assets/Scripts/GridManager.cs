using UnityEngine;
using UnityEngine.UI;

public class GridManager
{
    public void CalculateGridLayout(int gridSize, float spacing, int padding, Transform gridParent)
    {
        RectTransform rt = gridParent.GetComponent<RectTransform>();
        GridLayoutGroup gridLayoutGroup = gridParent.GetComponent<GridLayoutGroup>();

        float cellSize = (rt.rect.width - (gridSize - 1) * spacing - padding * 2) / gridSize;

        gridLayoutGroup.cellSize = new Vector2(cellSize, cellSize);
        gridLayoutGroup.spacing = new Vector2(spacing, spacing);
        gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayoutGroup.constraintCount = (int)gridSize;
        gridLayoutGroup.childAlignment = TextAnchor.MiddleCenter;
        gridLayoutGroup.padding = new RectOffset(padding, padding, padding, padding);
    }
}
