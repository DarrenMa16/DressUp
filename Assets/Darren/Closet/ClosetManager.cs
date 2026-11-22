using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ClosetManager : MonoBehaviour
{
    public static ClosetManager Instance { get; private set; }

    [Header("Data")]
    //Add all clothes in the game into this list of Scriptable Objects
    [SerializeField] private List<Clothing> catalog = new List<Clothing>();

    [Header("UI")]
    [SerializeField] private GameObject closetMenu;
    [SerializeField] private ClosetSlot slotPrefab;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private ClothingType startingTab = ClothingType.Tops;

    [Header("Input")]
    [Tooltip("Set to None to disable keyboard toggling (e.g. if the closet is always visible).")]
    [SerializeField] private KeyCode toggleKey = KeyCode.E;

    // Runtime state (the ScriptableObjects are never modified at runtime)
    private readonly HashSet<Clothing> owned = new HashSet<Clothing>();
    private readonly Dictionary<ClothingType, Clothing> equipped = new Dictionary<ClothingType, Clothing>();

    // UI state
    private readonly List<ClosetSlot> slotPool = new List<ClosetSlot>();
    private readonly List<Clothing> visibleItems = new List<Clothing>();
    private ClothingType currentTab;
    private bool menuActive;

    // Events
    public event Action<Clothing> OnItemPurchased;
    public event Action<Clothing> OnItemEquipped;
    public event Action<Clothing> OnItemUnequipped;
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

        // Use the asset's itemOwned flag as the STARTING state only.
        // Writing to it at runtime would permanently modify the asset in the editor.
        foreach (var item in catalog)
        {
            if (item != null && item.itemOwned)
                owned.Add(item);
        }
    }

    void Start()
    {
        currentTab = startingTab;
        RefreshUI();

        if (closetMenu != null)
            menuActive = closetMenu.activeSelf;
    }

    void Update()
    {
        if (toggleKey != KeyCode.None && Input.GetKeyDown(toggleKey))
            ToggleCloset();
    }

    // ---------- Menu ----------

    public void ToggleCloset()
    {
        menuActive = !menuActive;
        closetMenu.SetActive(menuActive);

        if (menuActive)
            RefreshUI();
    }

    // ---------- Tabs ----------

    public void SetTab(ClothingType type)
    {
        currentTab = type;
        RefreshUI();
        OnTabChanged?.Invoke(type);
    }

    public ClothingType CurrentTab => currentTab;

    // ---------- Ownership ----------

    public bool IsOwned(Clothing item) => item != null && owned.Contains(item);

    public bool TryPurchase(Clothing item)
    {
        if (item == null || IsOwned(item)) return false;

        // TODO: add a price field to Clothing, then check/spend currency here.
        // if (!CurrencyManager.Instance.TrySpend(item.price)) return false;

        owned.Add(item);
        OnItemPurchased?.Invoke(item);
        RefreshUI();
        return true;
    }

    // ---------- Equipping ----------

    public bool IsEquipped(Clothing item) =>
        item != null && equipped.TryGetValue(item.clothingType, out var current) && current == item;

    public Clothing GetEquipped(ClothingType type) =>
        equipped.TryGetValue(type, out var item) ? item : null;

    public void Equip(Clothing item)
    {
        if (!IsOwned(item)) return;

        // Swapping: unequip whatever is in this slot first
        if (equipped.TryGetValue(item.clothingType, out var previous) && previous != null && previous != item)
            OnItemUnequipped?.Invoke(previous);

        equipped[item.clothingType] = item;
        OnItemEquipped?.Invoke(item);
        RefreshUI();
    }

    public void Unequip(ClothingType type)
    {
        if (!equipped.TryGetValue(type, out var item) || item == null) return;

        equipped.Remove(type);
        OnItemUnequipped?.Invoke(item);
        RefreshUI();
    }

    // ---------- Slot interaction ----------

    private void OnSlotClicked(Clothing item)
    {
        if (!IsOwned(item))
        {
            // Not owned -> shop behavior.
            // Later: open a "Buy for X?" popup here and call TryPurchase on confirm.
            TryPurchase(item);
            return;
        }

        // Owned -> closet behavior (click again to take it off)
        if (IsEquipped(item))
            Unequip(item.clothingType);
        else
            Equip(item);
    }

    // ---------- UI ----------

    private void RefreshUI()
    {
        if (slotContainer == null || slotPrefab == null)
        {
            Debug.LogError("ClosetManager: slotContainer or slotPrefab is not assigned!");
            return;
        }

        // 1. Filter the catalog by the current tab
        visibleItems.Clear();
        foreach (var item in catalog)
        {
            if (item != null && item.clothingType == currentTab)
                visibleItems.Add(item);
        }

        // 2. Make sure there are enough slots (pooled, never destroyed)
        while (slotPool.Count < visibleItems.Count)
            slotPool.Add(Instantiate(slotPrefab, slotContainer));

        // 3. Bind visible items, hide the leftovers
        for (int i = 0; i < slotPool.Count; i++)
        {
            bool inUse = i < visibleItems.Count;
            slotPool[i].gameObject.SetActive(inUse);

            if (!inUse) continue;

            var item = visibleItems[i];
            slotPool[i].Bind(item, IsOwned(item), IsEquipped(item), OnSlotClicked);
        }

        // 4. Make sure layout groups catch up if the menu is open
        if (slotContainer is RectTransform rect && slotContainer.gameObject.activeInHierarchy)
            LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
    }
}