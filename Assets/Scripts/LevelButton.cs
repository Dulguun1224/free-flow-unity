using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelButton : MonoBehaviour
{
    public int levelIndex;
    public TextMeshProUGUI label;

    public void Init(int index)
    {
        levelIndex = index;
        label.text = index.ToString();
    }

    public void OnClick()
    {
        LevelLoader.selectedLevel = levelIndex;
        SceneManager.LoadScene("Level");
    }
}
