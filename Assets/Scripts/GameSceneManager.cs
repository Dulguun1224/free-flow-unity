using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

// This class is responsible for managing scenes in the application.
public class GameSceneManager : MonoBehaviour
{
    public void BacktoLevelMenu()
    {
        SceneManager.LoadScene("LevelMenu");
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
