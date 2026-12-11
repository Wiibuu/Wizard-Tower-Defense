using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("Spawn Points")]
    public Transform leftSpawn;
    public Transform rightSpawn;

    [Header("Manual Waves (Optional)")]
    public List<Wave> manualWaves = new List<Wave>();

    [Header("Boss Prefabs")]
    public List<GameObject> miniBossPrefabs = new List<GameObject>();
    public List<GameObject> bossPrefabs = new List<GameObject>();
    public List<GameObject> megaBossPrefabs = new List<GameObject>();

    [Header("Boss Settings")]
    public int miniBossInterval = 5;
    public int bossInterval = 20;
    public List<int> megaBossWaves = new List<int>();

    [Header("Scaling Settings")]
    public GameObject defaultEnemyPrefab;
    public float baseEnemyCount = 5;
    public float scalingFactor = 1f;

    [Header("Timing")]
    public float timeBetweenGroups = 2f;

    private int waveNumber = 1;

    void Start()
    {
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        while (true)
        {
            Wave waveToSpawn;

            if (waveNumber - 1 < manualWaves.Count)
            {
                waveToSpawn = manualWaves[waveNumber - 1];
            }
            else
            {
                waveToSpawn = GenerateScaledWave(waveNumber);
            }

            yield return StartCoroutine(SpawnWave(waveToSpawn));

            yield return new WaitUntil(() => EnemyRegistry.enemies.Count == 0);

            waveNumber++;
        }
    }

    IEnumerator SpawnWave(Wave wave)
    {
        bool alternateSide = false;

        foreach (EnemyGroup group in wave.groups)
        {
            for (int i = 0; i < group.count; i++)
            {
                switch (group.spawnPattern)
                {
                    case SpawnPattern.Left:
                        SpawnEnemy(group.enemyPrefab, leftSpawn);
                        break;

                    case SpawnPattern.Right:
                        SpawnEnemy(group.enemyPrefab, rightSpawn);
                        break;

                    case SpawnPattern.Random:
                        SpawnEnemy(group.enemyPrefab,
                            Random.value > 0.5f ? leftSpawn : rightSpawn);
                        break;

                    case SpawnPattern.Alternate:
                        SpawnEnemy(group.enemyPrefab,
                            alternateSide ? leftSpawn : rightSpawn);
                        alternateSide = !alternateSide;
                        break;

                    case SpawnPattern.BothSides:
                        SpawnEnemy(group.enemyPrefab, leftSpawn);
                        SpawnEnemy(group.enemyPrefab, rightSpawn);
                        break;
                }

                yield return new WaitForSeconds(group.spawnDelay);
            }

            yield return new WaitForSeconds(group.groupDelay);
        }
    }

    void SpawnEnemy(GameObject enemyPrefab, Transform spawnPoint)
    {
        if (enemyPrefab == null) return;

        Vector3 offset = new Vector3(0f, Random.Range(-1f, 1f), 0f);

        Instantiate(enemyPrefab, spawnPoint.position + offset, Quaternion.identity);
    }

    Wave GenerateScaledWave(int waveNum)
    {
        Wave wave = new Wave();
        wave.groups = new List<EnemyGroup>();

        // 🔹 Normal enemies
        EnemyGroup normal = new EnemyGroup();
        normal.enemyPrefab = defaultEnemyPrefab;
        normal.count = Mathf.RoundToInt(baseEnemyCount + waveNum * scalingFactor);
        normal.spawnDelay = 0.3f;
        normal.groupDelay = timeBetweenGroups;
        normal.spawnPattern = SpawnPattern.Random;

        wave.groups.Add(normal);

        // 🔸 Mini Boss
        if (waveNum % miniBossInterval == 0 && miniBossPrefabs.Count > 0)
        {
            EnemyGroup miniBoss = new EnemyGroup();
            miniBoss.enemyPrefab = GetRandom(miniBossPrefabs);
            miniBoss.count = 1;
            miniBoss.spawnPattern = SpawnPattern.Random;
            miniBoss.groupDelay = timeBetweenGroups;

            wave.groups.Add(miniBoss);
        }

        // 🔴 Boss
        if (waveNum % bossInterval == 0 && bossPrefabs.Count > 0)
        {
            EnemyGroup boss = new EnemyGroup();
            boss.enemyPrefab = GetRandom(bossPrefabs);
            boss.count = 1;
            boss.spawnPattern = SpawnPattern.BothSides; // feels impactful
            boss.groupDelay = timeBetweenGroups;

            wave.groups.Add(boss);
        }

        // 💀 Mega Boss (specific waves)
        if (megaBossWaves.Contains(waveNum) && megaBossPrefabs.Count > 0)
        {
            EnemyGroup mega = new EnemyGroup();
            mega.enemyPrefab = GetRandom(megaBossPrefabs);
            mega.count = 1;
            mega.spawnPattern = SpawnPattern.BothSides;
            mega.groupDelay = timeBetweenGroups * 2f;

            wave.groups.Add(mega);
        }

        return wave;
    }

    GameObject GetRandom(List<GameObject> list)
    {
        return list[Random.Range(0, list.Count)];
    }
}