using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public GameObject victoryPanel;
    public GameObject defeatPanel;

    public void ShowVictory()
    {
        victoryPanel.SetActive(true);
    }

    public void ShowDefeat()
    {
        defeatPanel.SetActive(true);
    }

    public void OnRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnBackToLevelSelect()
    {
        SceneManager.LoadScene("LevelSelect");
    }
}