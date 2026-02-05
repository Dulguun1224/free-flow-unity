using UnityEngine;
using UnityEngine.UI;

public class Cell : MonoBehaviour
{
    public Vector2Int gridPos;
    public bool isOccupied;
    public Color currentColor = Color.clear;
    private Image img;

    void Awake()
    {
        img = GetComponent<Image>();
        img.color = currentColor;
    }

    public void SetColor(Color color)
    {
        currentColor = color;
        img.color = color;
    }

    public bool ContainsPoint(Vector2 point)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(
            img.rectTransform,
            Camera.main.WorldToScreenPoint(point)
        );
    }
}
