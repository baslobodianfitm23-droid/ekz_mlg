// Scripts/Economy/CoinManager.cs
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    private const string COINS_KEY = "PlayerCoins";

    public int CurrentCoins { get; private set; }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        PlayerPrefs.DeleteKey(COINS_KEY);
        CurrentCoins = PlayerPrefs.GetInt(COINS_KEY, 500);
    }

    // Вызывается во время боя, когда враг убит
    public void AddCoins(int amount)
    {
        CurrentCoins += amount;
        Save();
    }

    // Вызывается в магазине/при покупке юнита
    public bool TrySpendCoins(int amount)
    {
        if (CurrentCoins < amount) return false;
        CurrentCoins -= amount;
        Save();
        return true;
    }

    void Save()
    {
        PlayerPrefs.SetInt(COINS_KEY, CurrentCoins);
        PlayerPrefs.Save();
    }
}