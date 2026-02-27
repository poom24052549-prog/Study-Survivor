using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 2f;
    public Transform player;

    void Start() => InvokeRepeating("Spawn", 0, spawnInterval);

    void Spawn()
    {
        Vector2 spawnPos = (Vector2)player.position + Random.insideUnitCircle.normalized * 10f;
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}