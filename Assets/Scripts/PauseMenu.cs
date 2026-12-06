using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject howToPlayPanel;

    [Header("Player")]
    [SerializeField] private GameObject player;

    private MonoBehaviour[] playerScripts;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private bool isPaused = false;
    private bool[] previousScriptStates;

    private void Awake()
    {
        pausePanel.SetActive(false);
        howToPlayPanel.SetActive(false);

        playerScripts = new MonoBehaviour[]
        {
            player.GetComponent<FirstPersonController>(),
            player.GetComponentInChildren<PlayerInteraction>(true),
            player.GetComponentInChildren<HotbarManager>(true),
            player.GetComponentInChildren<Gun>(true)
        };

        previousScriptStates = new bool[playerScripts.Length];
    }

    private void Update()
    {
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.IsDead)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else if (Time.timeScale > 0f)
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        if (isPaused || Time.timeScale == 0f)
            return;

        isPaused = true;

        Time.timeScale = 0f;
        AudioListener.pause = true;
        pausePanel.SetActive(true);

        SetPlayerControls(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        if (!isPaused)
            return;

        isPaused = false;

        Time.timeScale = 1f;
        AudioListener.pause = false;
        pausePanel.SetActive(false);
        howToPlayPanel.SetActive(false);

        SetPlayerControls(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenHowToPlay()
    {
        pausePanel.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    public void CloseHowToPlay()
    {
        howToPlayPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(mainMenuScene);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    private void SetPlayerControls(bool enabled)
    {
        for (int i = 0; i < playerScripts.Length; i++)
        {
            if (playerScripts[i] == null)
                continue;

            if (!enabled)
            {
                previousScriptStates[i] = playerScripts[i].enabled;
                playerScripts[i].enabled = false;
            }
            else
            {
                playerScripts[i].enabled = previousScriptStates[i];
            }
        }
    }

    public bool IsPaused()
    {
        return isPaused;
    }
}