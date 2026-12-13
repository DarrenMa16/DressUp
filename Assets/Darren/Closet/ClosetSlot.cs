using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using System.Reflection;

[System.Serializable]
public class ClosetSlot : MonoBehaviour
{
    [Header("Scripts")]
    [SerializeField] private AttributeIcons icons;
    //private SoundManager soundManager;

    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private Image slotImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text stat1;
    [SerializeField] private TMP_Text stat2;
    [SerializeField] private Image stat1Icon;
    [SerializeField] private Image stat2Icon;
    [SerializeField] private Image houseIconImage;
    [SerializeField] private Image priceTag;
    [SerializeField] private TMP_Text price;

    [Header("Colors")]
    [SerializeField] private Color ownedColor = Color.white;
    [SerializeField] private Color equippedColor = new Color(1f, 0.8f, 0.9f);
    [SerializeField] private Color lockedColor = new Color(0.35f, 0.35f, 0.35f);

    //Lock / Price Tag on Item
    [SerializeField] private GameObject lockedIndicator;
    
    //Border / Checkmark to Show Item is Equipped
    [SerializeField] private GameObject equippedIndicator;

    public Clothing Item { get; private set; }


    void Start()
    {
       // soundManager = FindFirstObjectByType<SoundManager>();
    }

    //Called by ClosetManager every time the grid refreshes
    public void Bind(Clothing item, bool isOwned, bool isEquipped, Sprite houseIcon,Action<Clothing> onClick)
    {
        Item = item;

        if(slotImage != null)
        {
            if (isEquipped)
            {
                slotImage.color = equippedColor;
            }
            else
            {
                slotImage.color = Color.white;
            }
        }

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

        //Set the price
        if(price != null)
        {
            price.text = "$" + item.itemCost.ToString("N0");
        }

        //Set the house icon
        if(houseIconImage != null)
        {
            houseIconImage.sprite = houseIcon;
        }

        //Set the locked indicator depending on the isOwned status
        // if(lockedIndicator != null)
        //     lockedIndicator.SetActive(!isOwned);
        
        //Set the equipped indicator depending on the isEquipped status
        if(equippedIndicator != null)
        {
            equippedIndicator.SetActive(isEquipped);
        }
        
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            onClick?.Invoke(item);
            //soundManager.PlayEquipItem();
            if(SoundManager.Instance != null)
                SoundManager.Instance.PlayEquipItem();
        });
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
        icon.sprite = icons.GetStatIcon(topStats[index].Key);
        text.text = topStats[index].Value.ToString("0.#");
    }
}
