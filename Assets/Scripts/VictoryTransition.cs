using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryTransition : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string victoryScene = "Victory";

    [Header("Transition Settings")]
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private float transitionDelay = 3f;
    [SerializeField] private float fadeDuration = 2f;

    private bool transitioning = false;

    private void Awake()
    {
        fadeOverlay.alpha = 0f;
        fadeOverlay.blocksRaycasts = false;
        fadeOverlay.interactable = false;
    }

    public void LoadVictoryScene()
    {
        if (transitioning)
            return;

        if (!Application.CanStreamedLevelBeLoaded(victoryScene))
        {
            Debug.LogError("Cannot load scene: " + victoryScene);
            return;
        }

        transitioning = true;

        Debug.Log("Victory transition started");

        StartCoroutine(Transition());
    }

    private IEnumerator Transition()
    {
        yield return new WaitForSecondsRealtime(transitionDelay);

        Debug.Log("Starting fade out");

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

        Debug.Log("Fade complete");

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Loading scene: " + victoryScene);

        SceneManager.LoadScene(victoryScene);
    }
}