using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    public GameOverUI gameOverUI;

    private int livesRemaining = 3; 
    private bool gameEnded = false;

    void Awake() { Instance = this; }

    public void OnEnemyReachedBase()
    {
        if (gameEnded) return;

        livesRemaining--;
        Debug.Log("Враг дошёл до базы! Жизней осталось: " + livesRemaining);

        if (livesRemaining <= 0)
        {
            OnDefeat();
        }
    }

    public void OnVictory()
    {
        if (gameEnded) return;
        gameEnded = true;
        Debug.Log("Победа!");
        gameOverUI.ShowVictory();
    }

    public void OnDefeat()
    {
        if (gameEnded) return;
        gameEnded = true;
        Debug.Log("Поражение!");
        gameOverUI.ShowDefeat();
    }
}