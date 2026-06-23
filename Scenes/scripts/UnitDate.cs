using UnityEngine;

[CreateAssetMenu(fileName = "UnitData", menuName = "Game/UnitData")]
public class UnitData : ScriptableObject
{
    public string unitName;
    public Sprite sprite;
    public int cost = 50;          // цена в монетах
    public int maxHealth = 100;
    public float attackDamage = 10f;
    public float attackRate = 1f;  // атак в секунду
    public float attackRange = 4f; // дальность по горизонтали (вся строка обычно)
    public GameObject projectilePrefab; // снаряд, если нужен (можно null для мгновенного попадания)
}