using UnityEngine;
using System.Collections.Generic;

public class SpawnInstance : MonoBehaviour
{
    
    static int maxEnemies = 1;
    public static int currentEnemyCount = 0;

    [SerializeField] GameObject enemyPrefab;
    [SerializeField] SpawnInstance otherSpawnPoint;
    protected float distanceToPlayer;

    void Start()
    {
        distanceToPlayer = Vector2.Distance(transform.position, Player.Instance.transform.position);
    }

    void Update()
    {
        distanceToPlayer = Vector2.Distance(transform.position, Player.Instance.transform.position);

        // Only spawn if this spawn point is further to the player than the other spawn point
        if (distanceToPlayer >= otherSpawnPoint.distanceToPlayer)
        {
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        if (currentEnemyCount >= maxEnemies) return;
        
        GameObject enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        currentEnemyCount++;
    }
}