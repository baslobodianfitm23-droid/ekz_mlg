using UnityEngine;
using System.Collections.Generic;
public class Enemy : MonoBehaviour
{
    public float maxHealth = 50f;
    public float speed = 1f;
    public int coinsOnDeath = 10;
    public int row;
    private float currentHealth;
    void Start()
    {
        currentHealth = maxHealth;
    }
    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;
        if (transform.position.x < GridManager.Instance.origin.x - 1f)
        {
            LevelManager.Instance.OnEnemyReachedBase();
            EnemyManager.Instance.UnregisterEnemy(this);
            Destroy(gameObject);
        }
    }
    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            CoinManager.Instance.AddCoins(coinsOnDeath);
            EnemyManager.Instance.UnregisterEnemy(this);
            Destroy(gameObject);
        }
    }
    void OnDestroy()
    {
    }
}