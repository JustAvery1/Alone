using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class Gun : MonoBehaviour
{
    [Header("Gun Settings")]
    public float damage = 25f;
    public float range = 50f;
    public float fireRate = 3f;

    [Header("Ammunition")]
    public int magazineSize = 12;
    public int reserveAmmo = 36;
    public float reloadTime = 1.5f;
    public int maxReserveAmmo = 120;

    [Header("References")]
    public Camera playerCamera;
    public ParticleSystem muzzleFlash;
    public AudioSource audioSource;

    [Header("Sounds")]
    public AudioClip gunshotSound;
    public AudioClip reloadSound;
    public AudioClip emptySound;

    [Header("UI")]
    public TMP_Text ammoText;
    public GameObject reloadingPanel;
    public Slider reloadingBar;
    public TMP_Text reloadingText;

    private int currentAmmo;
    private float nextFireTime = 0f;
    private bool isReloading = false;

    void Awake()
    {
        currentAmmo = magazineSize;
    }

    void OnEnable()
    {
        UpdateAmmoUI();
    }

    void OnDisable()
    {
        StopAllCoroutines();
        isReloading = false;
        
        if (reloadingPanel != null)
            reloadingPanel.SetActive(false);

        if (reloadingBar != null)
            reloadingBar.value = 0f;

        if (reloadingText != null)
            reloadingText.text = "";

        if (ammoText != null)
            ammoText.text = "";
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (isReloading)
            return;

        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetMouseButtonDown(0) &&
            Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + 1f / fireRate;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (currentAmmo <= 0)
        {
            PlaySound(emptySound);
            return;
        }

        currentAmmo--;

        if (muzzleFlash != null)
            muzzleFlash.Play();

        PlaySound(gunshotSound);

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            MonsterHealth boss = hit.collider.GetComponentInParent<MonsterHealth>();
            if (boss != null)
            {
                Debug.Log("Collider found, taking damage");
                boss.TakeDamage(damage);
            }

            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        UpdateAmmoUI();
    }

    private IEnumerator Reload()
    {
        if (currentAmmo == magazineSize || reserveAmmo <= 0)
            yield break;

        isReloading = true;

        PlaySound(reloadSound);

        if (reloadingPanel != null)
            reloadingPanel.SetActive(true);

        if (reloadingBar != null)
            reloadingBar.value = 0f;

        float elapsedTime = 0f;

        while (elapsedTime < reloadTime)
        {
            elapsedTime += Time.deltaTime;

            if (reloadingBar != null)
            {
                reloadingBar.value = Mathf.Clamp01(elapsedTime / reloadTime);
            }
            
            float remainingTime = Mathf.Max(reloadTime - elapsedTime, 0f);
            
            if (reloadingText != null)
            {
                reloadingText.text = "  Reloading...\n\n" + remainingTime.ToString("F1") + "s";
            }
            
            yield return null;
        }

        int ammoNeeded = magazineSize - currentAmmo;

        int ammoToLoad = Mathf.Min(ammoNeeded, reserveAmmo);

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        isReloading = false;

        if (reloadingPanel != null)
        {
            reloadingPanel.SetActive(false);
        }

        UpdateAmmoUI();
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = currentAmmo + " / " + reserveAmmo;
        }
    }

    public int AddAmmo(int amount)
    {
        if (amount <= 0)
            return 0;

        int ammoAdded = Mathf.Min(amount, 
            Mathf.Max(0, maxReserveAmmo - reserveAmmo));

        reserveAmmo += ammoAdded;

        UpdateAmmoUI();

        return ammoAdded;
    }
}