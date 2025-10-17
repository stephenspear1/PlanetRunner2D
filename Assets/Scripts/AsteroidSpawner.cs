using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;   // assign your asteroid prefab here
    public Transform playerTransform;   // assign Player transform here
    public float spawnInterval = 10f;   // seconds between spawns
    public float spawnHeight = 12f;     // units above the player to spawn
    public float horizontalRange = 2f;  // random X offset from player
    public bool spawnOverPlayerX = true;// if true spawn around player's x; else use spawner's x

    private float timer;

    void Start()
    {
        timer = 0;
    }

    void Update()
    {
        if (playerTransform == null || asteroidPrefab == null)
            return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnAsteroid();
            timer = 0f;
        }
    }

    void SpawnAsteroid()
    {
        // choose spawn X
        float spawnX;
        if (spawnOverPlayerX)
        {
            spawnX = playerTransform.position.x + Random.Range(-horizontalRange, horizontalRange);
        }
        else
        {
            spawnX = transform.position.x + Random.Range(-horizontalRange, horizontalRange);
        }

        Vector2 spawnPos = new Vector2(spawnX, playerTransform.position.y + spawnHeight);
        Instantiate(asteroidPrefab, spawnPos, Quaternion.identity);
    }
}