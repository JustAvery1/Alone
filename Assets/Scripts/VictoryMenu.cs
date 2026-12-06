using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryMenu : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string gameplayScene = "Alone";
    [SerializeField] private string mainMenuScene = "MainMenu";

    private void Awake()
    {
        Debug.Log("Victory scene Awake called");
        Debug.Log("Active scene: " + SceneManager.GetActiveScene().name);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(gameplayScene);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuScene);
    }
}