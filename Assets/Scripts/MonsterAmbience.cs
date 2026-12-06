using UnityEngine;
using System.Collections;

public class MonsterAmbience : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource ambientSource;
    [SerializeField] private AudioSource introductionSource;

    [Header("Growl Sounds")]
    [SerializeField] private AudioClip growlOne;
    [SerializeField] private AudioClip growlTwo;

    [Header("Timing")]
    [SerializeField] private float minDelay = 5f;
    [SerializeField] private float maxDelay = 15f;

    private bool playFirstGrowl = true;
    private Coroutine growlCoroutine;

    private void Start()
    {
        StartGrowling();
    }

    public void StartGrowling()
    {
        if (growlCoroutine == null)
        {
            growlCoroutine = StartCoroutine(GrowlRoutine());
        }
    }

    private IEnumerator GrowlRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));

            while (introductionSource != null && introductionSource.isPlaying)
            {
                yield return null;
            }

            AudioClip clip = playFirstGrowl
                ? growlOne
                : growlTwo;

            playFirstGrowl = !playFirstGrowl;

            if (clip != null && ambientSource != null)
            {
                ambientSource.clip = clip;
                ambientSource.Play();

                while (ambientSource.isPlaying)
                {
                    if (introductionSource != null && introductionSource.isPlaying)
                    {
                        ambientSource.Stop();
                        break;
                    }

                    yield return null;
                }
            }
        }
    }

    public void StopGrowling()
    {
        if (growlCoroutine != null)
        {
            StopCoroutine(growlCoroutine);
            growlCoroutine = null;
        }

        if (ambientSource != null)
        {
            ambientSource.Stop();
        }
    }

    private void OnDisable()
    {
        StopGrowling();
    }
}