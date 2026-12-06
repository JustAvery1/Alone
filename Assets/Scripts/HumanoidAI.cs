
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CreatureAI : MonoBehaviour
{
    public enum State
    {
        Idle,
        Chase,
        Attack,
        Dead
    }

    public State currentState = State.Idle;

    [Header("References")]
    public Transform player;
    public Animator animator;

    [Header("Movement")]
    public float walkSpeed = 1f;
    public float runSpeed = 4f;
    public float wanderRadius = 25f;

    [Header("Detection")]
    public float detectionRange = 15f;
    public float loseRange = 25f;
    public float attackRange = 1.5f;
    public float attackDelay = 1f;
    public float attackDamage = 5f;

    [Header("Pathfinding")]
    public float searchRadius = 8f;
    public float repathInterval = 0.5f;
    private float nextPathUpdate;
    private bool circling = false;

    private NavMeshAgent agent;
    private Vector3 spawnPosition;
    private bool canWalk = true;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        spawnPosition = transform.position;

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    void Update()
    {
        if (currentState == State.Dead || player == null || !agent.isOnNavMesh)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (currentState != State.Attack)
        {
            if (distance <= detectionRange)
            {
                currentState = State.Chase;
            }
            else if (distance > loseRange)
            {
                currentState = State.Idle;
            }
        }

        switch (currentState)
        {
            case State.Idle:
                Idle();
                break;

            case State.Chase:
                Chase(distance);
                break;

            case State.Attack:
                agent.isStopped = true;
                break;
        }
    }

    void Idle()
    {
        circling = false;
        nextPathUpdate = 0f;

        animator.SetBool("IsRunning", false);

        agent.speed = walkSpeed;
        agent.stoppingDistance = 0.3f;
        agent.isStopped = !canWalk;

        if (!canWalk) 
        {
            return;
        }

        if (!agent.pathPending &&(!agent.hasPath || agent.remainingDistance <= 0.3f))
        {
            PickDestination();
        }
    }

    void PickDestination()
    {
        Vector3 randomPosition = spawnPosition + Random.insideUnitSphere * wanderRadius;

        if (NavMesh.SamplePosition(randomPosition, out NavMeshHit hit, 10f, agent.areaMask))
        {
            agent.SetDestination(hit.position);
        }
    }

    
    void Chase(float distance)
    {
        if (distance <= attackRange)
        {
            StartAttack();
            return;
        }

        agent.speed = runSpeed;
        agent.isStopped = false;
        agent.updateRotation = true;

        if (Time.time >= nextPathUpdate)
        {
            nextPathUpdate = Time.time + repathInterval;

            NavMeshPath path = new NavMeshPath();

            if (NavMesh.SamplePosition(
                player.position,
                out NavMeshHit hit,
                1.5f,
                agent.areaMask)
                && agent.CalculatePath(hit.position, path)
                && path.status == NavMeshPathStatus.PathComplete)
            {
                circling = false;
                agent.stoppingDistance = attackRange;
                agent.SetPath(path);
            }
            else
            {
                agent.stoppingDistance = 0.2f;

                if (!circling || !agent.hasPath ||
                    agent.remainingDistance <= 0.5f)
                {
                    FindAlternativeDestination();
                }
            }
        }

        animator.SetBool("IsRunning", agent.velocity.magnitude > 0.15f);
    }

    void FindAlternativeDestination()
    {
        NavMeshPath bestPath = null;
        float bestDistance = Mathf.Infinity;

        for (int i = 0; i < 16; i++)
        {
            float angle = i * Mathf.PI * 2f / 16f;

            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * searchRadius;

            Vector3 candidate = player.position + offset;

            candidate.y = transform.position.y;

            if (!NavMesh.SamplePosition(
                candidate,
                out NavMeshHit hit,
                3f,
                agent.areaMask))
            {
                continue;
            }

            if (Vector3.Distance(
                transform.position, hit.position) < 2f)
            {
                continue;
            }

            NavMeshPath path = new NavMeshPath();

            if (!agent.CalculatePath(hit.position, path))
                continue;

            if (path.status != NavMeshPathStatus.PathComplete)
                continue;

            float distanceToPlayer = Vector3.Distance(
                hit.position, player.position
            );

            if (distanceToPlayer < bestDistance)
            {
                bestDistance = distanceToPlayer;
                bestPath = path;
            }
        }

        if (bestPath != null)
        {
            circling = agent.SetPath(bestPath);
        }
        else
        {
            circling = false;
            agent.ResetPath();
        }
    }

    void StartAttack()
    {
        if (currentState == State.Attack)
            return;

        currentState = State.Attack;
        agent.isStopped = true;

        animator.SetBool("IsRunning", false);
        animator.SetTrigger("Attack");

        StartCoroutine(DelayedAttack());
    }

    private IEnumerator DelayedAttack()
    {
        yield return new WaitForSeconds(attackDelay);

        if (currentState != State.Attack)
            yield break;

        if (player == null || PlayerHealth.Instance == null)
            yield break;

        if (Vector3.Distance(transform.position, player.position) <= attackRange)
        {
            PlayerHealth.Instance.TakeDamage(attackDamage);
        }
    }

    public void FinishAttack()
    {
        if (!isActiveAndEnabled)
            return;

        if (currentState != State.Attack)
            return;

        if (agent == null || !agent.isActiveAndEnabled)
            return;

        if (!agent.isOnNavMesh)
            return;


        currentState = State.Chase;
        agent.isStopped = false;
    }

    public void StartWalking()
    {
        canWalk = true;
    }

    public void StopWalking()
    {
        canWalk = false;
    }

    public void Die()
    {
        if (currentState == State.Dead)
            return;

        currentState = State.Dead;

        agent.isStopped = true;
        agent.ResetPath();

        animator.SetBool("IsRunning", false);
        animator.ResetTrigger("Attack");
        animator.SetBool("IsDead", true);
    }
}
