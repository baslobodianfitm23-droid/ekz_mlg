using UnityEngine;
using System.Collections.Generic;
public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;
    private List<Enemy> activeEnemies = new List<Enemy>();
    void Awake()
    {
        Instance = this;
    }
    public void RegisterEnemy(Enemy e)
    {
        activeEnemies.Add(e);
    }
    public void UnregisterEnemy(Enemy e)
    {
        activeEnemies.Remove(e);
    }
    public List<Enemy> GetEnemiesInRow(int row)
    {
        List<Enemy> result = new List<Enemy>();
        foreach (var e in activeEnemies)
        {
            if (e != null && e.row == row) result.Add(e);
        }
        return result;
    }
    public int GetActiveEnemyCount()
    {
        return activeEnemies.Count;
    }
}