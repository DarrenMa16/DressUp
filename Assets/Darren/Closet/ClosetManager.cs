using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ClosetManager : MonoBehaviour
{
    public static ClosetManager Instance { get; private set; }

    [Header("Data")]
    //Add all clothes in the game into this list of Scriptable Objects
    [SerializeField] private List<Clothing> catalog = new List<Clothing>();
    [SerializeField] private HouseIconLibrary houseIcons;

    [Header("UI")]
    [SerializeField] private GameObject closetMenu;
    [SerializeField] private ClosetSlot slotPrefab;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private ClothingType startingTab = ClothingType.Tops;

    [Header("Scroll Rect")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform scrollArea;
    [SerializeField] private float minPanelHeight = 1000f;
    [SerializeField] private float maxPanelHeight = 3100f;
    [SerializeField] private float heightOffset = 300f;

    //Houses whose catalogue is unlocked
    //Base - always available
    public bool IsHouseUnlocked(House house) => CatalogueState.IsUnlocked(house);
    public event Action<House, bool> OnHouseUnlocked;

    // Runtime state (the ScriptableObjects are never modified at runtime)
    private readonly HashSet<Clothing> owned = new HashSet<Clothing>();
    private readonly Dictionary<ClothingType, Clothing> equipped = new Dictionary<ClothingType, Clothing>();

    // UI state
    private readonly List<ClosetSlot> slotPool = new List<ClosetSlot>();
    private readonly List<Clothing> visibleItems = new List<Clothing>();
    private ClothingType currentTab;

    // Events
    public event Action<Clothing> OnItemPurchased;
    public event Action<Clothing> OnItemEquipped;
    public event Action<Clothing> OnItemUnequipped;
    public event Action<Clothing> OnItemSelected;
    public event Action<ClothingType> OnTabChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        foreach (var item in catalog)
        {
            if (item != null && item.itemOwned)
                owned.Add(item);
        }

        ResetScroll();
    }

    void Start()
    {
        currentTab = startingTab;
        RefreshUI();
        //Reset Scroll so it'll always be at the top
        ResetScroll();
    }

    // --- Tab Switching --- //
    public void SetTab(ClothingType type)
    {
        currentTab = type;
        RefreshUI();
        ResetScroll();
        OnTabChanged?.Invoke(type);
    }

    public ClothingType CurrentTab
    {
        get { return currentTab; }
    }

    // --- Ownership --- //

    public bool IsOwned(Clothing item) => item != null && owned.Contains(item);

    // public bool TryPurchase(Clothing item)
    // {
    //     if (item == null || IsOwned(item)) return false;

    //     // TODO: add a price field to Clothing, then check/spend currency here.
    //     // if (!CurrencyManager.Instance.TrySpend(item.price)) return false;

    //     owned.Add(item);
    //     OnItemPurchased?.Invoke(item);
    //     RefreshUI();
    //     return true;
    // }

    // --- House Ownership --- //
    public void SetHouseUnlocked(House house, bool unlocked)
    {
        bool changed = CatalogueState.Set(house, unlocked);

        if(!changed) return;

        if (!unlocked)
        {
            for(int i = 0; i < catalog.Count; i++)
            {
                Clothing item = catalog[i];
                if (item != null && item.house == house && IsEquipped(item))
                {
                    Unequip(item.clothingType);
                }
            }
        }
        
        RefreshUI();
        OnHouseUnlocked?.Invoke(house, unlocked);
    }

    // --- Equipping --- //

    //What is worn in this category?
    //Check the dictionary has an entry for this category
    //Ex. Head Accessory
    //Return null if nothing is found
    public Clothing GetEquipped(ClothingType type)
    {
        if(equipped.ContainsKey(type))
            return equipped[type];
        
        return null;
    }

    //Is this exact item being worn?
    //What's worn in this item's category & check whether that is the item
    public bool IsEquipped(Clothing item)
    {
        if(item == null) return false;

        return GetEquipped(item.clothingType) == item;
    }

    public void Equip(Clothing item)
    {
        //Can't wear something you don't own
        if(!IsOwned(item) || !IsHouseUnlocked(item.house)) return;

        //When Equipping a Dress, Unequip the Top & Bottoms
        //When Equipping a Top or Bottom, Unequip the Dress
        if(item.clothingType == ClothingType.Dress)
        {
            Unequip(ClothingType.Tops);
            Unequip(ClothingType.Bottoms);
        }
        else if(item.clothingType == ClothingType.Tops || item.clothingType == ClothingType.Bottoms)
        {
            Unequip(ClothingType.Dress);
        }

        if (equipped.TryGetValue(item.clothingType, out var previous) && previous != null && previous != item)
            OnItemUnequipped?.Invoke(previous);

        //Check if something else is already worn in that category
        equipped[item.clothingType] = item;
        OnItemEquipped?.Invoke(item);
        RefreshUI();
    }

    public void UnequipAll()
    {
        //Do nothing if there is nothing equipped
        if(equipped.Count == 0) return;

        //Copy the worn items first
        //About to clear the dictionary
        List<Clothing> worn = new List<Clothing>(equipped.Values);
        equipped.Clear();

        //Announce the removal of each item for listeners
        for(int i = 0; i < worn.Count; i++)
        {
            OnItemUnequipped?.Invoke(worn[i]);
        }

        RefreshUI();
    }

    // Returns a list of all currently equipped items
    public List<Clothing> GetEquippedItems()
    {
        return new List<Clothing>(equipped.Values);
    }

    public void Unequip(ClothingType type)
    {
        if (!equipped.TryGetValue(type, out var item) || item == null) return;

        equipped.Remove(type);
        OnItemUnequipped?.Invoke(item);
        RefreshUI();
    }

    // --- Slot interaction --- //

    private void OnSlotClicked(Clothing item)
    {
        //See if item was selected
        OnItemSelected?.Invoke(item);

        //Not Owned = Shop Behaviour
        // if (!IsOwned(item))
        // {
        //     //Add in Pop Up to Confirm Purchase
        //     TryPurchase(item);
        //     return;
        // }

        //Owned = closet behavior (click again to take it off)
        if (IsEquipped(item))
            Unequip(item.clothingType);
        else
            Equip(item);
    }

    // --- UI --- //

    public void RefreshUI()
    {
        if (slotContainer == null || slotPrefab == null)
        {
            //Debug.LogError("ClosetManager: slotContainer or slotPrefab is not assigned!");
            return;
        }

        //Filter the catalog by the current tab
        visibleItems.Clear();
        for(int i = 0; i < catalog.Count; i++)
        {
            Clothing item = catalog[i];

            if(item != null && item.clothingType == currentTab && IsHouseUnlocked(item.house))
            {
                visibleItems.Add(item);
            }
        }

        //Make sure there are enough slots
        while (slotPool.Count < visibleItems.Count)
            slotPool.Add(Instantiate(slotPrefab, slotContainer));

        //Bind visible items, hide the leftovers
        for (int i = 0; i < slotPool.Count; i++)
        {
            bool inUse = i < visibleItems.Count;
            slotPool[i].gameObject.SetActive(inUse);

            if (!inUse) continue;

            var item = visibleItems[i];
            slotPool[i].Bind(item, IsOwned(item), IsEquipped(item), houseIcons.GetIcon(item.house), OnSlotClicked);
        }

        //Resize Scroll Rect everytime the UI is refreshed
        ResizeScroll();

        //Make sure layout groups catch up if the menu is open
        // if (slotContainer is RectTransform rect && slotContainer.gameObject.activeInHierarchy)
        //     LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
    }

    //--- Scroll Rect ---//
    private void ResetScroll()
    {
        if(scrollRect == null) return;
        Canvas.ForceUpdateCanvases();
        scrollRect.StopMovement();
        scrollRect.verticalNormalizedPosition = 1f;
    }

    private void ResizeScroll()
    {
        if(scrollRect == null || scrollRect.content == null || scrollArea == null) return;

        RectTransform content = scrollRect.content;

        //Let layout group calculate the content's real height first
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);

        float contentHeight = LayoutUtility.GetPreferredHeight(content);
        float height = Mathf.Clamp(contentHeight, minPanelHeight, maxPanelHeight);

        scrollArea.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height + heightOffset);
    }


    //--- Automatically Populate the Catalog with Clothing Items --//
    #if UNITY_EDITOR
    [ContextMenu("Populate Catalog")]
    private void PopulateCatalog()
    {
        UnityEditor.Undo.RecordObject(this, "Populate Catalog");
        catalog.Clear();

        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:Clothing");

        for(int i = 0; i < guids.Length; i++)
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[i]);
            Clothing item = UnityEditor.AssetDatabase.LoadAssetAtPath<Clothing>(path);
            
            if (item != null)
                catalog.Add(item);
        }
        UnityEditor.EditorUtility.SetDirty(this);
    }
    #endif
}