using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 2f;
    public int maxEnemies = 10;

    public float roomMinX = -9.5f;
    public float roomMaxX = 9.5f;
    public float roomMinY = -5f;
    public float roomMaxY = 5f;
    public float spawnMargin = 1f;

    private float nextSpawnTime = 0f;

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            int currentEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;
            if (currentEnemies < maxEnemies)
            {
                SpawnEnemy();
            }
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void SpawnEnemy()
    {
        int edge = Random.Range(0, 4);
        Vector2 spawnPos = Vector2.zero;

        switch (edge)
        {
            case 0:
                spawnPos = new Vector2(Random.Range(roomMinX + spawnMargin, roomMaxX - spawnMargin), roomMaxY - spawnMargin);
                break;
            case 1:
                spawnPos = new Vector2(Random.Range(roomMinX + spawnMargin, roomMaxX - spawnMargin), roomMinY + spawnMargin);
                break;
            case 2:
                spawnPos = new Vector2(roomMinX + spawnMargin, Random.Range(roomMinY + spawnMargin, roomMaxY - spawnMargin));
                break;
            case 3:
                spawnPos = new Vector2(roomMaxX - spawnMargin, Random.Range(roomMinY + spawnMargin, roomMaxY - spawnMargin));
                break;
        }

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
