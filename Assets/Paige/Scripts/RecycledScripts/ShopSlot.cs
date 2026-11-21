using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ShopSlot : MonoBehaviour, IPointerClickHandler
{
    [Header("UI References")]
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private TMP_Text stockText;
    [SerializeField] private Image itemImage;

    [Header("Empty Slot")]
    [SerializeField] private Sprite emptySprite;

    private string itemName;
    private int price;
    private int stock;
    private Sprite itemSprite;
    private bool hasItem;

    // References set externally
    private ShopItem linkedShopItem;
    private ShopSystem shopSystem;

    public void SetItem(string name, int itemPrice, int itemStock, Sprite sprite)
    {
        itemName = name;
        price = itemPrice;
        stock = itemStock;
        itemSprite = sprite;
        hasItem = true;

        // Update UI
        if (itemNameText != null)
            itemNameText.text = name;
        
        if (priceText != null)
            priceText.text = $"{itemPrice} coins";
        
        if (stockText != null)
        {
            // Display "∞" for infinite stock (-1), otherwise show number
            string stockDisplay = itemStock == -1 ? "∞" : itemStock.ToString();
            stockText.text = $"Stock: {stockDisplay}";
        }
        
        if (itemImage != null)
        {
            itemImage.sprite = sprite;
            itemImage.enabled = true;
            itemImage.color = Color.white;
        }
    }

    public void SetLinkedShopItem(ShopItem shopItem)
    {
        linkedShopItem = shopItem;
    }

    public void SetShopSystem(ShopSystem system)
    {
        shopSystem = system;
    }

    public void ClearSlot()
    {
        itemName = "";
        price = 0;
        stock = 0;
        itemSprite = null;
        hasItem = false;
        linkedShopItem = null;
        shopSystem = null;

        // Update UI
        if (itemNameText != null)
            itemNameText.text = "";
        
        if (priceText != null)
            priceText.text = "";
        
        if (stockText != null)
            stockText.text = "";
        
        if (itemImage != null)
        {
            if (emptySprite != null)
            {
                itemImage.sprite = emptySprite;
                itemImage.enabled = true;
            }
            else
            {
                itemImage.sprite = null;
                itemImage.enabled = false;
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!hasItem || linkedShopItem == null)
            return;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OnBuyClick();
        }
    }

    private void OnBuyClick()
    {
        if (shopSystem != null && linkedShopItem != null)
        {
            bool success = shopSystem.BuyItem(linkedShopItem, 1);
            
            if (success)
            {
                Debug.Log($"Successfully purchased {linkedShopItem.itemData.itemName}!");
            }
        }
        else
        {
            Debug.LogWarning("ShopSystem or linked item not set!");
        }
    }

    public bool HasItem() => hasItem;
    public string GetItemName() => itemName;
}