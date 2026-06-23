// Scripts/UI/LevelSelectUI.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelSelectUI : MonoBehaviour
{
    public TMP_Text coinsText;
    public Transform levelListParent;   // вертикальный список слева (Vertical Layout Group)
    public GameObject levelButtonPrefab;
    public LevelData[] levels;          // сюда в инспекторе кидаешь Level1Data, Level2Data, Level3Data

    void Start()
    {
        RefreshCoins();
        BuildLevelList();
    }

    void RefreshCoins()
    {
        coinsText.text = "Coins: " + CoinManager.Instance.CurrentCoins;
    }

    void BuildLevelList()
    {
        foreach (var level in levels)
        {
            GameObject btnObj = Instantiate(levelButtonPrefab, levelListParent);
            btnObj.GetComponentInChildren<TMP_Text>().text = level.levelName;

            Button btn = btnObj.GetComponent<Button>();
            btn.onClick.AddListener(() => LoadLevel(level.sceneName));
        }
    }

    void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}