
using UnityEngine;
using UnityEngine.AI;

public class CreatureSpawner : MonoBehaviour
{
    [Header("Creature")]
    public GameObject creaturePrefab;

    [Header("Spawn Settings")]
    public Transform[] spawnPoints;
    public bool spawnOnce = true;

    private bool hasSpawned = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (spawnOnce && hasSpawned)
            return;

        SpawnCreatures();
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
                hasSpawned = true;

                EnemyHealth health = creature.GetComponent<EnemyHealth>();

                if (health != null)
                {
                    health.completesObjective = true;
                    health.objectiveID = "kill_creature";
                    health.progressAmount = 1;
                }
            }
        }
    }
}
