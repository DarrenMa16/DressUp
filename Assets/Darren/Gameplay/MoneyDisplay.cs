using TMPro;
using System;
using UnityEngine;
using UnityEngine.UI;

public class MoneyDisplay : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ShopManager shop;

    [Header("Top: Budget")]
    [SerializeField] private TMP_Text budgetText;

    [Header("Bottom: Cart")]
    [SerializeField] public GameObject cartObject;
    [SerializeField] private TMP_Text cartText;
    [SerializeField] private Image cartImage;
    [SerializeField] private Color cartNormalColor = Color.white;
    [SerializeField] private Color cartOverBudgetColor = Color.red;

    [Header("Popup")]
    [SerializeField] private GameObject notEnoughMoneyPopup;
    [SerializeField] private GameObject wearClothesPopup;

    void Start()
    {
        PlayerWallet.OnBudgetChanged += OnBudgetChanged;
        shop.closetManager.OnItemEquipped += OnOutfitChanged;
        shop.closetManager.OnItemUnequipped += OnOutfitChanged;

        RefreshBudget();
        RefreshCart();

        //Turn off popup
        InsufficientFund_ClosePopup();
        WearClothes_ClosePopup();
    }

    void OnDestroy()
    {
        PlayerWallet.OnBudgetChanged -= OnBudgetChanged;

        if (shop == null || shop.closetManager == null) return;
        shop.closetManager.OnItemEquipped -= OnOutfitChanged;
        shop.closetManager.OnItemUnequipped -= OnOutfitChanged;
    }

    private void OnBudgetChanged(float budget)
    {
        RefreshBudget();
        RefreshCart();
    }

    private void OnOutfitChanged(Clothing item)
    {
        RefreshCart();
    }

    public void ShoppingCart_Show()
    {
        cartObject.SetActive(true);
    }

    public void InsufficientFund_ShowPopup()
    {
        notEnoughMoneyPopup.SetActive(true);
    }

    public void InsufficientFund_ClosePopup()
    {
        notEnoughMoneyPopup.SetActive(false);
    }

    public void WearClothes_ShowPopup()
    {
        wearClothesPopup.SetActive(true);
    }

    public void WearClothes_ClosePopup()
    {
        wearClothesPopup.SetActive(false);
    }

    private void RefreshBudget()
    {
        if (budgetText == null) return;
        budgetText.text = "$" + PlayerWallet.Budget.ToString("N0");
    }

    private void RefreshCart()
    {
        if (cartText == null) return;

        float total = shop.GetTotalEquippedPrice();
        cartText.text = "$" + total.ToString();
        cartImage.color = total > PlayerWallet.Budget ? cartOverBudgetColor : cartNormalColor;
        cartText.color = total > PlayerWallet.Budget ? cartOverBudgetColor : cartNormalColor;
    }
}