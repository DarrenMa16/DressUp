using UnityEngine;
using TMPro;
using System;

public class CurrencySystem : MonoBehaviour 
{
    [Header("Settings")]
    [SerializeField] private int startingCoins = 0;
    
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI coinsText;

    private int currentCoins;

    // Singleton pattern
    public static CurrencySystem Instance { get; private set; }

    // Event for when coins change (other systems can subscribe)
    public event Action<int> OnCoinsChanged;

    void Awake() 
    {
        if (Instance == null) 
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persist across scenes
            currentCoins = startingCoins;
            UpdateCoinsUI();
        }
        else 
        {
            Destroy(gameObject);
        }
    }

    public void AddCoins(int amount) 
    {
        if (amount < 0)
        {
            Debug.LogWarning("Use RemoveCoins for negative amounts");
            return;
        }

        currentCoins += amount;
        UpdateCoinsUI();
        OnCoinsChanged?.Invoke(currentCoins);
    }

    public bool RemoveCoins(int amount) 
    {
        if (amount < 0)
        {
            Debug.LogWarning("Amount cannot be negative");
            return false;
        }

        if (currentCoins >= amount) 
        {
            currentCoins -= amount;
            UpdateCoinsUI();
            OnCoinsChanged?.Invoke(currentCoins);
            return true;
        }
        
        return false;
    }

    public bool HasEnoughCoins(int amount)
    {
        return currentCoins >= amount;
    }

    public int GetCoins() 
    {
        return currentCoins;
    }

    private void UpdateCoinsUI()
    {
        if (coinsText != null)
        {
            coinsText.text = currentCoins.ToString();
        }
    }
}