using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;

    [Header("References")]
    public Animator animator;
    public NavMeshAgent agent;
    public MonoBehaviour creatureAI;

    [Header("Despawn Settings")]
    public float despawnDelay = 10f;

    [Header("Objective Settings")]
    public bool completesObjective = false;
    public string objectiveID;
    public int progressAmount = 1;

    [Header("Audio")]
    [SerializeField] private AudioSource bulletImpact;

    private float currentHealth;
    private bool isDead = false;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (bulletImpact != null)
        {
            bulletImpact.Play();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (creatureAI != null)
        {
            creatureAI.StopAllCoroutines();
            creatureAI.enabled = false;
        }

        if (agent != null && agent.enabled)
        {
            agent.enabled = false;
        }

        animator.ResetTrigger("Attack");
        animator.SetBool("IsRunning", false);
        animator.SetTrigger("IsDead");

        if (ObjectiveManager.Instance != null)
        {
            Debug.Log("ObjectiveManager Exists");
        }

        if (completesObjective)
        {
            Debug.Log("Objective Completed");
        }

        if (completesObjective && ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.AddProgress(objectiveID, progressAmount);
        }
    }

    public void FinishDeath()
    {
        if (!isDead)
            return;

        Destroy(gameObject, despawnDelay);
    }
}