using UnityEngine;

public class LevelLoader : MonoBehaviour
{
    public static int selectedLevel = 0;
    public int totalCells = 25;
    public GameObject cellPrefab;
    public Transform plane;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnCell();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnCell()
    {
        for (int i = 1; i <= totalCells; i++)
        {
            Instantiate(cellPrefab, plane);
        }

    }
}
