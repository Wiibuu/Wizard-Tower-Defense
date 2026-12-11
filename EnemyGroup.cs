using UnityEngine;

[System.Serializable]
public class EnemyGroup
{
    public GameObject enemyPrefab;

    [Header("Group Settings")]
    public int count = 5;
    public float spawnDelay = 0.3f;
    public float groupDelay = 2f;

    [Header("Spawn Pattern")]
    public SpawnPattern spawnPattern = SpawnPattern.Random;
}