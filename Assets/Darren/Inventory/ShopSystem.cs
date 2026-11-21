using UnityEngine;
using TMPro;
using System;

[Serializable]
public class ShopItem
{
    public ItemData itemData;
    public int price;
    public int stock = -1; // -1 = infinite stock
}

public class ShopSystem : MonoBehaviour 
{
    [Header("Shop Items")]
    [SerializeField] private ShopItem[] itemsForSale;

    [Header("UI")]
    [SerializeField] private GameObject shopMenu;
    [SerializeField] private ShopSlot[] shopSlots;
    [SerializeField] private TextMeshProUGUI playerCoinsText;

    private bool menuActive;

    // Singleton pattern
    public static ShopSystem Instance { get; private set; }

    // Events
    public event Action<ShopItem, int> OnItemPurchased;
    public event Action<ShopItem, int> OnItemSold;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (shopMenu != null)
        {
            shopMenu.SetActive(false);
            menuActive = false;
        }
        
        RefreshShopUI();
        
        // Subscribe to currency changes
        if (CurrencySystem.Instance != null)
        {
            CurrencySystem.Instance.OnCoinsChanged += UpdateCoinsDisplay;
        }
    }

    private void Update()
    {
        // Press R to toggle shop
        if (Input.GetKeyDown(KeyCode.R))
        {
            ToggleShop();
        }
    }

    public void ToggleShop()
    {
        menuActive = !menuActive;
        
        // Activate menu first
        shopMenu.SetActive(menuActive);
        
        if (menuActive)
        {
            RefreshShopUI();
            UpdateCoinsDisplay(CurrencySystem.Instance.GetCoins());
            
            // Force second refresh next frame (same fix as inventory)
            StartCoroutine(RefreshUINextFrame());
        }
    }

    public void CloseShop()
    {
        menuActive = false;
        if (shopMenu != null)
        {
            shopMenu.SetActive(false);
        }
    }

    private System.Collections.IEnumerator RefreshUINextFrame()
    {
        yield return null;
        RefreshShopUI();
    }

    public bool BuyItem(ShopItem shopItem, int quantity = 1)
    {
        if (shopItem == null || shopItem.itemData == null)
        {
            Debug.LogError("Invalid shop item");
            return false;
        }

        if (quantity <= 0)
        {
            Debug.LogWarning("Quantity must be positive");
            return false;
        }

        // Check if item is for sale
        if (!IsForSale(shopItem))
        {
            Debug.Log($"{shopItem.itemData.itemName} is not for sale");
            return false;
        }

        // Check stock
        if (shopItem.stock != -1 && shopItem.stock < quantity)
        {
            Debug.Log($"Not enough stock! Available: {shopItem.stock}");
            return false;
        }

        int totalCost = shopItem.price * quantity;

        // Check if player has enough coins
        if (CurrencySystem.Instance == null)
        {
            Debug.LogError("CurrencySystem.Instance is null!");
            return false;
        }

        if (!CurrencySystem.Instance.HasEnoughCoins(totalCost))
        {
            Debug.Log($"Not enough coins! Need {totalCost}, have {CurrencySystem.Instance.GetCoins()}");
            return false;
        }

        // Process purchase
        CurrencySystem.Instance.RemoveCoins(totalCost);
        
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(shopItem.itemData, quantity);
        }

        // Update stock
        if (shopItem.stock != -1)
        {
            shopItem.stock -= quantity;
        }

        RefreshShopUI();

        // Fire event
        OnItemPurchased?.Invoke(shopItem, quantity);

        Debug.Log($"Purchased {quantity}x {shopItem.itemData.itemName} for {totalCost} coins");
        return true;
    }

    public bool SellItem(ItemData itemData, int quantity, int sellPrice)
    {
        if (itemData == null)
        {
            Debug.LogError("Cannot sell null item");
            return false;
        }

        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager.Instance is null!");
            return false;
        }

        // Check if player has the item
        if (!InventoryManager.Instance.HasItem(itemData, quantity))
        {
            Debug.Log($"You don't have {quantity}x {itemData.itemName}");
            return false;
        }

        // Remove from inventory
        if (InventoryManager.Instance.RemoveItem(itemData, quantity))
        {
            // Add coins
            int totalValue = sellPrice * quantity;
            if (CurrencySystem.Instance != null)
            {
                CurrencySystem.Instance.AddCoins(totalValue);
            }

            Debug.Log($"Sold {quantity}x {itemData.itemName} for {totalValue} coins");
            return true;
        }

        return false;
    }

    public void RestockItem(ShopItem shopItem, int amount)
    {
        if (shopItem == null || amount <= 0)
        {
            Debug.LogWarning("Invalid restock parameters");
            return;
        }

        if (shopItem.stock == -1)
        {
            Debug.Log($"{shopItem.itemData.itemName} has infinite stock");
            return;
        }

        shopItem.stock += amount;
        RefreshShopUI();
        Debug.Log($"Restocked {shopItem.itemData.itemName} by {amount}. New stock: {shopItem.stock}");
    }

    public bool IsForSale(ShopItem shopItem)
    {
        return Array.Exists(itemsForSale, item => item == shopItem);
    }

    public ShopItem[] GetItemsForSale()
    {
        return itemsForSale;
    }

    private void RefreshShopUI()
    {
        if (shopSlots == null || shopSlots.Length == 0)
            return;

        for (int i = 0; i < shopSlots.Length; i++)
        {
            if (i < itemsForSale.Length && itemsForSale[i].itemData != null)
            {
                ShopItem item = itemsForSale[i];
                shopSlots[i].SetItem(
                    item.itemData.itemName,
                    item.price,
                    item.stock,
                    item.itemData.itemSprite
                );
                shopSlots[i].SetLinkedShopItem(item);
                shopSlots[i].SetShopSystem(this); // Pass reference to ShopSystem
            }
            else
            {
                shopSlots[i].ClearSlot();
            }
        }
    }

    private void UpdateCoinsDisplay(int coins)
    {
        if (playerCoinsText != null)
        {
            playerCoinsText.text = $"Your Coins: {coins}";
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        if (CurrencySystem.Instance != null)
        {
            CurrencySystem.Instance.OnCoinsChanged -= UpdateCoinsDisplay;
        }
    }
}