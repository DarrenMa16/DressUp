using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;

[System.Serializable]
public class ClosetSlot : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text stat1;
    [SerializeField] private TMP_Text stat2;
    [SerializeField] private Image stat1Icon;
    [SerializeField] private Image stat2Icon;

    [Header("Stat Icons")]
    [SerializeField] private Sprite cuteIcon;
    [SerializeField] private Sprite cuntyIcon;
    [SerializeField] private Sprite darkIcon;
    [SerializeField] private Sprite simpleIcon;
    [SerializeField] private Sprite glamourousIcon;

    [Header("Colors")]
    [SerializeField] private Color ownedColor = Color.white;
    [SerializeField] private Color lockedColor = new Color(0.35f, 0.35f, 0.35f);

    //Lock / Price Tag on Item
    [SerializeField] private GameObject lockedIndicator;
    
    //Border / Checkmark to Show Item is Equipped
    [SerializeField] private GameObject equippedIndicator;

    public Clothing Item { get; private set; }

    //Called by ClosetManager every time the grid refreshes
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

        ShowStats(item);
        
        //Set the locked indicator depending on the isOwned status
        if(lockedIndicator != null)
            lockedIndicator.SetActive(!isOwned);
        
        //Set the equipped indicator depending on the isEquipped status
        if(equippedIndicator != null)
            equippedIndicator.SetActive(isEquipped);
        
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick?.Invoke(item));
    }

    //Show item's 2 highest stats
    private void ShowStats(Clothing item)
    {
        //Sort from highest to lowest
        var topStats = item.stats.OrderByDescending(entry => entry.Value).Take(2).ToList();

        //Stat 1
        ShowStat(stat1Icon, stat1, topStats, 0);

        //Stat2
        ShowStat(stat2Icon, stat2, topStats, 1);
    }

    //Fills in one icon + text pair
    //Hides them if the item has no stats
    // -- List<KeyValuePair<Stats, float>> topStats: The list of the item's top stats, sorted from highest to lowest
    private void ShowStat(Image icon, TMP_Text text, List<KeyValuePair<Stats, float>> topStats, int index)
    {
        bool hasStat = index < topStats.Count;

        //Set the gameobject active it has a stat to show
        icon.gameObject.SetActive(hasStat);
        text.gameObject.SetActive(hasStat);

        if(!hasStat) return;

        //Fill in the icon and text with the stat's value
        icon.sprite = GetStatIcon(topStats[index].Key);
        text.text = topStats[index].Value.ToString("0.#");
    }

    //Picks the icon that matches the stat attribute
    private Sprite GetStatIcon(Stats stat)
    {
        switch (stat)
        {
            case Stats.Cute: return cuteIcon;
            case Stats.Cunty: return cuntyIcon;
            case Stats.Dark: return darkIcon;
            case Stats.Simple: return simpleIcon;
            case Stats.Glamourous: return glamourousIcon;
            default: return null;
        }
    }
}
