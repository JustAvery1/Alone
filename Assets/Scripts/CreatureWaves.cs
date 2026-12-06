using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CreatureWaves : MonoBehaviour
{
    [Header("Creature")]
    public GameObject creaturePrefab;

    [Header("Spawn Settings")]
    public Transform[] spawnPoints;
    public bool spawnOnce = true;
    
    [Header("Wave Settings")]
    [SerializeField] private int waveCount = 3;
    [SerializeField] private int creaturesPerWave = 5;
    [SerializeField] private float waveDelay = 15f;

    private bool wavesStarted = false;

    public void StartWaves()
    {
        Debug.Log("Waves Started, Creatures Spawning");

        if (wavesStarted)
            return;

        wavesStarted = true;

        StartCoroutine(SpawnWaves());
    }

    private IEnumerator SpawnWaves()
    {
        for (int wave = 0; wave < waveCount; wave++)
        {
            for (int i = 0; i < creaturesPerWave; i++)
            {
                SpawnCreatures();
            }


            if (wave < waveCount - 1)
            {
                yield return new WaitForSeconds(waveDelay);
            }
        }
    }

    private void SpawnCreatures()
    {
        if (creaturePrefab == null)
            return;

        foreach (Transform spawnPoint in spawnPoints)
        {
            if (spawnPoint == null)
                continue;

            if (NavMesh.SamplePosition(spawnPoint.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                GameObject creature = Instantiate(creaturePrefab, hit.position, spawnPoint.rotation);

                EnemyHealth health = creature.GetComponent<EnemyHealth>();

                if (health != null)
                {
                    health.completesObjective = true;
                    health.objectiveID = "kill_all_creatures";
                    health.progressAmount = 1;
                }
            }
        }
    }
}
