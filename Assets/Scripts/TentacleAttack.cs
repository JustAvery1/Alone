using System.Collections;
using UnityEngine;

public class TentacleAttack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform impactPoint;
    [SerializeField] private Transform player;

    [Header("Attack Settings")]
    [SerializeField] private float minAttackDelay = 3f;
    [SerializeField] private float maxAttackDelay = 7f;
    [SerializeField] private float slamChance = 0.5f;

    [Header("Slam Settings")]
    [SerializeField] private float slamRadius = 6f;
    [SerializeField] private float maxDamage = 25f;
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private float upwardForce = 1f;

    [Header("Audio")]
    [SerializeField] private AudioSource slamAudio;
    [SerializeField] private AudioSource slamAudio2;

    private bool attacking = false;
    private bool slamActive = false;

    private Coroutine attackRoutine;

    private void OnEnable()
    {
        attackRoutine = StartCoroutine(AttackLoop());
    }

    private void OnDisable()
    {
        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }

        attacking = false;
        slamActive = false;
    }

    private IEnumerator AttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(minAttackDelay, maxAttackDelay)
            );

            attacking = true;

            if (Random.value < slamChance)
            {
                slamActive = true;
                animator.SetTrigger("Slam");
            }
            else
            {
                slamActive = false;
                animator.SetTrigger("Swing");
            }

            yield return new WaitUntil(() =>
                !animator.GetCurrentAnimatorStateInfo(0).IsName("Idle")
            );

            yield return new WaitUntil(() =>
                animator.GetCurrentAnimatorStateInfo(0).IsName("Idle")
                && !animator.IsInTransition(0)
            );

            attacking = false;
            slamActive = false;

            Debug.Log(gameObject.name + " finished attacking");
        }
    }

    public void SlamImpact()
    {
        if (!isActiveAndEnabled || !slamActive)
            return;

        slamActive = false;

        if (slamAudio != null)
        {
            slamAudio.Play();
        }

        if (slamAudio2 != null)
        {
            slamAudio2.Play();
        }

        Vector3 direction = player.position - impactPoint.position;

        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance >= slamRadius)
            return;

        float strength = 1f - (distance / slamRadius);

        float damage = maxDamage * strength;

        PlayerHealth health = player.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(damage);
        }

        FirstPersonController controller = player.GetComponent<FirstPersonController>();

        if (controller != null)
        {
            Vector3 force = direction.normalized * knockbackForce + Vector3.up * upwardForce;
            controller.ApplyKnockback(force * strength);
        }
    }

    public void FinishAttack()
    {
        attacking = false;
        slamActive = false;

        Debug.Log(gameObject.name + " finished attacking");
    }

    private void OnDrawGizmosSelected()
    {
        if (impactPoint == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(impactPoint.position, slamRadius);
    }
}