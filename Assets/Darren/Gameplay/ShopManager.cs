using System;
using UnityEngine;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    [Header("Script Reference")]
    [SerializeField] public ClosetManager closetManager;
    [SerializeField] public MoneyDisplay moneyDisplay;

    // Fired when the player can't afford the outfit
    public event Action OnPurchaseFailed;

    public float GetTotalEquippedPrice()
    {
        List<Clothing> worn = closetManager.GetEquippedItems();
        float total = 0f;

        for (int i = 0; i < worn.Count; i++)
        {
            if (worn[i] != null)
                total += worn[i].itemCost;
        }

        return total;
    }

    public bool IsWithinBudget()
    {
        return GetTotalEquippedPrice() <= PlayerWallet.Budget;
    }

    // Connect this to the shopping cart button
    public void ConfirmOutfit()
    {
        float total = GetTotalEquippedPrice();

        if (!PlayerWallet.TrySpend(total))
        {
            OnPurchaseFailed?.Invoke();
            moneyDisplay.ShowPopup();
            return;
        }

        // Outfit accepted -> continue to next step
    }
}