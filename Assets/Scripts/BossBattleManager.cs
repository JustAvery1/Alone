using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class BossBattleManager : MonoBehaviour
{
    [Header("Boss Settings")]
    [SerializeField] private float introductionDuration = 3f;
    [SerializeField] private MonoBehaviour[] tentacleAttackScripts;

    [Header("Audio")]
    [SerializeField] private AudioSource introductionSound;
    [SerializeField] private AudioSource bossMusic;
    [SerializeField] private AudioSource lightsOut;
    [SerializeField] private AudioSource lightsOut2;


    [Header("Ending Settings")]
    [SerializeField] private Animator[] tentacleAnimators;
    [SerializeField] private GameObject[] tentacleObjects;

    [SerializeField] private float retreatDuration = 3f;

    [SerializeField] private PortalAnimation portalAnimation;
    [SerializeField] private GameObject portalSurface;

    [SerializeField] private float portalCloseDuration = 3f;

    [Header("Events")]
    public UnityEvent onBattleStarted;
    public UnityEvent onBattleEnded;

    [SerializeField] private FloodlightManager floodlightManager;

    [SerializeField] private MonsterAmbience monsterAmbience;

    private bool battleStarted = false;
    private bool battleActive = false;

    private void Awake()
    {
        SetTentacleAttacks(false);
    }

    public void StartBattle()
    {
        if (battleStarted)
            return;

        battleStarted = true;

        StartCoroutine(BattleIntroduction());
    }

    private IEnumerator BattleIntroduction()
    {

        if (introductionSound != null)
        {
            introductionSound.Play();
        }

        yield return new WaitForSeconds(introductionDuration);

        battleActive = true;

        if (bossMusic != null)
        {
            bossMusic.Play();
        }

        floodlightManager.TurnOff();

        if (lightsOut2 != null)
        {
            lightsOut2.Play();
        }

        if (lightsOut != null)
        {
            lightsOut.Play();
        }

        SetTentacleAttacks(true);

        onBattleStarted?.Invoke();

        Debug.Log("Boss battle started");
    }

    public void EndBattle()
    {
        Debug.Log("EndBattle method here");
        Debug.Log(battleActive);

        if (!battleActive)
            return;

        battleActive = false;

        SetTentacleAttacks(false);

        if (monsterAmbience != null)
        {
            monsterAmbience.StopGrowling();
        }

        Debug.Log("Starting ending sequence");
        StartCoroutine(EndingSequence());
    }

    private IEnumerator EndingSequence()
    {
        Debug.Log("Inside coroutine");
        foreach (Animator animator in tentacleAnimators)
        {
            if (animator != null)
            {
                animator.ResetTrigger("Slam");
                animator.ResetTrigger("Swing");

                animator.SetTrigger("Retreat");
            }
        }

        yield return new WaitForSeconds(retreatDuration);

        foreach (GameObject tentacle in tentacleObjects)
        {
            if (tentacle != null)
            {
                tentacle.SetActive(false);
            }
        }

        Debug.Log("Closing portal");
        if (portalAnimation != null)
        {
            portalAnimation.ClosePortal();
        }

        yield return new WaitForSeconds(portalCloseDuration);

        if (portalSurface != null)
        {
            portalSurface.SetActive(false);
        }

        if (bossMusic != null)
        {
            bossMusic.Stop();
        }

        onBattleEnded?.Invoke();

        Debug.Log("Boss battle ended");
    }

    private void SetTentacleAttacks(bool enabled)
    {
        foreach (MonoBehaviour script in tentacleAttackScripts)
        {
            if (script != null)
            {
                script.enabled = enabled;
            }
        }
    }

    public bool IsBattleActive()
    {
        return battleActive;
    }

    public void CompleteFinalObjective()
    {
        ObjectiveManager.Instance.AddProgress("shoot_monster", 1);
    }

    public void PlayIntroductionSound()
    {
        if (introductionSound != null)
        {
            introductionSound.Play();
        }
    }
}