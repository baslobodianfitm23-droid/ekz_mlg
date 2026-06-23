using UnityEngine;

public class Unit : MonoBehaviour
{
    public UnitData data;
    public int row;
    public int col;

    private float currentHealth;
    private float attackTimer;
    private Enemy currentTarget;

    void Start()
    {
        currentHealth = data.maxHealth;
        if (data.sprite != null)
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.sprite = data.sprite;
        }
    }

    void Update()
    {
        currentTarget = FindTargetInRow();

        if (currentTarget != null)
        {
            attackTimer += Time.deltaTime;
            if (attackTimer >= 1f / data.attackRate)
            {
                attackTimer = 0f;
                Attack(currentTarget);
            }
        }
    }

    Enemy FindTargetInRow()
    {
        Enemy closest = null;
        float closestDist = float.MaxValue;

        foreach (var enemy in EnemyManager.Instance.GetEnemiesInRow(row))
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist <= data.attackRange && dist < closestDist)
            {
                closest = enemy;
                closestDist = dist;
            }
        }
        return closest;
    }

    void Attack(Enemy target)
    {
        if (data.projectilePrefab != null)
        {
            GameObject proj = Instantiate(data.projectilePrefab, transform.position, Quaternion.identity);
            Projectile p = proj.GetComponent<Projectile>();
            if (p != null) p.Init(target, data.attackDamage);
        }
        else
        {
            target.TakeDamage(data.attackDamage);
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            GridManager.Instance.ClearSlot(row, col);
            Destroy(gameObject);
        }
    }
}