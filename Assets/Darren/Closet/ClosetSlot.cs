using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

[System.Serializable]
public class ClosetSlot : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text stat1;
    [SerializeField] private TMP_Text stat2;

    [Header("Colors")]
    [SerializeField] private Color ownedColor = Color.white;
    [SerializeField] private Color lockedColor = new Color(0.35f, 0.35f, 0.35f);

    //Lock / Price Tag on Item
    [SerializeField] private GameObject lockedIndicator;
    //Border / Checkmark to Show Item is Equipped
    [SerializeField] private GameObject equippedIndicator;

    public Clothing Item { get; private set; }

    public void Bind(Clothing item, bool isOwned, bool isEquipped, Action<Clothing> onClick)
    {
        Item = item;

        if(iconImage != null)
        {
            iconImage.sprite = item.icon;
            
            //Change item color depending on own status
            if (isOwned)
                iconImage.color = ownedColor;
            else
                iconImage.color = lockedColor;
        }
        
        if(lockedIndicator != null)
            lockedIndicator.SetActive(!isOwned);
        
        if(equippedIndicator != null)
            equippedIndicator.SetActive(isEquipped);
        
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick?.Invoke(item));
    }
}
