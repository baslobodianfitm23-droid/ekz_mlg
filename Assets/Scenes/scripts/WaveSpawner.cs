using UnityEngine;
using System.Collections;
using System.Collections.Generic;
[System.Serializable]
public class WaveEnemy
{
    public GameObject enemyPrefab;
    public int row;
    public float delayBeforeSpawn = 1f;
}
[System.Serializable]
public class Wave
{
    public List<WaveEnemy> enemies;
}
public class WaveSpawner : MonoBehaviour
{
    public List<Wave> waves;
    public float timeBetweenWaves = 5f;
    private int currentWaveIndex = 0;
    public int CurrentWaveIndex => currentWaveIndex;
    public int TotalWaves => waves.Count;
    void Start()
    {
        StartCoroutine(RunWaves());
    }
    IEnumerator RunWaves()
    {
        while (currentWaveIndex < waves.Count)
        {
            yield return StartCoroutine(SpawnWave(waves[currentWaveIndex]));
            currentWaveIndex++;
            if (currentWaveIndex < waves.Count)
            {
                yield return new WaitForSeconds(timeBetweenWaves);
            }
        }
        StartCoroutine(CheckVictory());
    }
    IEnumerator SpawnWave(Wave wave)
    {
        foreach (var we in wave.enemies)
        {
            yield return new WaitForSeconds(we.delayBeforeSpawn);
            SpawnEnemy(we.enemyPrefab, we.row);
        }
    }
    void SpawnEnemy(GameObject prefab, int row)
    {
        Vector2 spawnPos = new Vector2(
            GridManager.Instance.origin.x + GridManager.Instance.columns * GridManager.Instance.cellWidth + 1f,
            GridManager.Instance.GetWorldPosition(row, 0).y
        );
        GameObject enemyObj = Instantiate(prefab, spawnPos, Quaternion.identity);
        Enemy enemy = enemyObj.GetComponent<Enemy>();
        enemy.row = row;
        EnemyManager.Instance.RegisterEnemy(enemy);
    }
    IEnumerator CheckVictory()
    {
        while (EnemyManager.Instance.GetActiveEnemyCount() > 0)
        {
            yield return new WaitForSeconds(0.5f);
        }
        LevelManager.Instance.OnVictory();
    }
}