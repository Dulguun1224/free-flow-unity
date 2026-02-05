using UnityEngine;
using UnityEngine.UI;

public class Dot : MonoBehaviour
{
    public Cell parentCell;
    public Color dotColor;
    private GameBoard gameBoard;

    void Awake()
    {
        gameBoard = FindFirstObjectByType<GameBoard>();
        GetComponent<Button>().onClick.AddListener(OnClickDot);
    }

    void OnClickDot()
    {
        gameBoard.StartPath(parentCell, dotColor);
    }
}
