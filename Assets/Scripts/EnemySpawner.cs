using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Transform spawnPoint;
    public Health playerHealth;

    private EnemyController spawnedEnemy;

    void Awake()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError(name + ": no enemy prefabs assigned.");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogError(name + ": spawn point is not assigned.");
            return;
        }

        if (playerHealth == null)
        {
            Debug.LogError(name + ": player Health is not assigned.");
            return;
        }

        SpawnRandomEnemy();
    }

    private void SpawnRandomEnemy()
    {
        int index = Random.Range(0, enemyPrefabs.Length);
        GameObject prefab = enemyPrefabs[index];

        if (prefab == null)
        {
            Debug.LogError(name + ": enemy prefab at index " + index + " is missing.");
            return;
        }

        GameObject enemyObject = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        enemyObject.name = prefab.name;
        Debug.Log("Spawned enemy: " + prefab.name);

        spawnedEnemy = enemyObject.GetComponent<EnemyController>();
        if (spawnedEnemy == null)
        {
            Debug.LogError(name + ": " + prefab.name + " has no EnemyController component.");
            return;
        }

        spawnedEnemy.SetTarget(playerHealth);
    }

    public EnemyController GetSpawnedEnemy()
    {
        return spawnedEnemy;
    }
}
