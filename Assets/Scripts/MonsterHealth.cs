using UnityEngine;
using UnityEngine.Events;

public class MonsterHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 200f;
    [SerializeField] private bool vulnerable = false;

    [Header("Events")]
    public UnityEvent onBossDefeated;

    private float currentHealth;
    private bool defeated = false;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        Debug.Log("TakeDamage called: " + damage);
        Debug.Log("Defeated: " + defeated);
        Debug.Log("Vulnerable: " + vulnerable);

        if (defeated || !vulnerable || damage <= 0f)
            return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        Debug.Log("Monster health: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Defeat();
        }
    }

    public void SetVulnerable(bool value)
    {
        if (value)
        {
            Debug.Log("Monster is now vulnerable");
        }
        vulnerable = value;
    }

    private void Defeat()
    {
        if (defeated)
            return;
        
        Debug.Log("Monster Defeated, Invoking BossBattleManager.EndBattle");
        defeated = true;
        vulnerable = false;
        onBossDefeated?.Invoke();
    }
}