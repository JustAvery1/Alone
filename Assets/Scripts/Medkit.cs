using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class Medkit : MonoBehaviour
{
    [Header("Healing Settings")]
    public float healAmount = 35f;
    public float healTime = 5f;

    [Header("UI")]
    public GameObject healingPanel;
    public Slider healingBar;
    public TMP_Text healingText;

    [Header("Audio")]
    [SerializeField] private AudioSource medkitAudio;

    private bool isHealing = false;

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            if (isHealing)
            {
                CancelHealing();
            }
            else
            {
                StartCoroutine(UseMedkit());
            }
        }
    }

    private IEnumerator UseMedkit()
    {
        if (PlayerHealth.Instance.GetCurrentHealth() >= PlayerHealth.Instance.maxHealth)
        {
            yield break;
        }

        isHealing = true;

        if (medkitAudio != null)
        {
            medkitAudio.Play();
        }

        healingPanel.SetActive(true);
        healingBar.value = 0f;

        float elapsedTime = 0f;

        while (elapsedTime < healTime)
        {
            elapsedTime += Time.deltaTime;

            healingBar.value = Mathf.Clamp01(elapsedTime / healTime);
            float remainingTime = Mathf.Max(healTime - elapsedTime, 0f);

            healingText.text = "Applying medkit...\n\n" + remainingTime.ToString("F1") + "s";
            yield return null;
        }

        bool healed = PlayerHealth.Instance.Heal(healAmount);

        isHealing = false;
        healingPanel.SetActive(false);

        if (medkitAudio != null)
        {
            medkitAudio.Stop();
        }

        if (healed)
        {
            HotbarManager.Instance.RemoveItem(2);
        }
    }

    void OnDisable()
    {
        CancelHealing();
    }

    public void CancelHealing()
    {
        if (medkitAudio != null)
        {
            medkitAudio.Stop();
        }

        StopAllCoroutines();

        isHealing = false;

        if (healingBar != null)
        {
            healingBar.value = 0f;
        }

        if (healingPanel != null)
        {
            healingPanel.SetActive(false);
        }
    }
}