using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject howToPlayPanel;

    [Header("Scene Settings")]
    [SerializeField] private string gameplayScene = "Alone";

    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private float fadeDuration = 1.5f;

    private bool loading = false;

    private void Awake()
    {
        Time.timeScale = 1f;

        fadeOverlay.alpha = 0f;
        fadeOverlay.blocksRaycasts = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        mainMenuPanel.SetActive(true);
        howToPlayPanel.SetActive(false);
    }

    public void PlayGame()
    {
        if (loading)
            return;

        loading = true;

        StartCoroutine(TransitionToGame());
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game");

        Application.Quit();
    }

    public void OpenHowToPlay()
    {
        mainMenuPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    public void CloseHowToPlay()
    {
        howToPlayPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    private IEnumerator TransitionToGame()
    {
        fadeOverlay.blocksRaycasts = true;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            fadeOverlay.alpha = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            yield return null;
        }

        fadeOverlay.alpha = 1f;

        Time.timeScale = 1f;

        yield return SceneManager.LoadSceneAsync(gameplayScene);
    }
}