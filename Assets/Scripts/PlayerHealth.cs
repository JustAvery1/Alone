using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;

    [Header("Health")]
    public float maxHealth = 100f;
    private float currentHealth;
    private bool isDead = false;

    [SerializeField] private GameObject healingPanel;

    [Header("UI")]
    public Slider healthBar;
    public TMP_Text healthText;
    public GameObject deathPanel;

    [Header("Audio")]
    [SerializeField] private AudioSource punchedAudio;

    [Header("Death Settings")]
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private HotbarManager hotbarManager;
    [SerializeField] private Gun gun;
    [SerializeField] private Medkit medkit;

    public bool IsDead => isDead;

    void Awake()
    {
        Instance = this;
        currentHealth = maxHealth;
    }

    void Start()
    {
        healthBar.maxValue = maxHealth;
        deathPanel.SetActive(false);

        UpdateHealthUI();
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        if (isDead || damage <= 0)
            return;

        currentHealth = Mathf.Max(currentHealth - damage, 0f);

        if (punchedAudio != null)
        {
            punchedAudio.Play();
        }

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public bool Heal(float amount)
    {
        if (isDead || currentHealth >= maxHealth || amount <= 0)
            return false;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        UpdateHealthUI();
        return true;
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    private void UpdateHealthUI()
    {
        healthBar.value = currentHealth + 1;

        healthText.text = Mathf.CeilToInt(currentHealth) + "/" + maxHealth;
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Time.timeScale = 0f;
        AudioListener.pause = true;

        GetComponent<FirstPersonController>().enabled = false;

        if (playerInteraction != null)
            playerInteraction.enabled = false;

        if (hotbarManager != null)
            hotbarManager.enabled = false;

        if (gun != null)
            gun.enabled = false;

        if (medkit != null)
        {
            medkit.CancelHealing();
            medkit.enabled = false;
        }

        if (healingPanel != null)
            healingPanel.SetActive(false);

        deathPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}