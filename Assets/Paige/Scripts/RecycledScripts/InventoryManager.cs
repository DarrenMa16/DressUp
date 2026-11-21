using System.Collections.Generic;
using UnityEngine;
using System;

public class InventoryManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject inventoryMenu;
    [SerializeField] private ItemSlot[] itemSlots;

    // Internal tracking: ItemData -> quantity
    private Dictionary<ItemData, int> inventory = new Dictionary<ItemData, int>();
    
    private bool menuActive;

    // Singleton pattern
    public static InventoryManager Instance { get; private set; }

    // Events
    public event Action<ItemData, int> OnItemAdded;
    public event Action<ItemData, int> OnItemRemoved;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("InventoryManager Instance set on: " + gameObject.name);
        }
        else
        {
            Debug.LogWarning("Duplicate InventoryManager found and destroyed: " + gameObject.name);
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (inventoryMenu != null)
        {
            // IMPORTANT: Activate once to initialize all UI components
            inventoryMenu.SetActive(true);
            
            // Force UI update to initialize all slots
            UpdateInventoryUI();
            
            // Then immediately hide it
            inventoryMenu.SetActive(false);
            menuActive = false;
        }
        else
        {
            Debug.LogError("Inventory Menu is not assigned in InventoryManager!");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        menuActive = !menuActive;
        
        // CRITICAL: Activate menu FIRST, then update UI
        inventoryMenu.SetActive(menuActive);
        
        // Then refresh UI when opening inventory
        if (menuActive)
        {
            Debug.Log($"Opening inventory. Current items in inventory: {inventory.Count}");
            foreach (var kvp in inventory)
            {
                Debug.Log($"  - {kvp.Key.itemName}: {kvp.Value}");
            }
            
            // Force update immediately after activation
            UpdateInventoryUI();
            
            // Force another update on next frame (this mimics what happens on "second open")
            StartCoroutine(RefreshUINextFrame());
        }
    }
    
    private System.Collections.IEnumerator RefreshUINextFrame()
    {
        yield return null; // Wait one frame
        UpdateInventoryUI();
        // Debug.Log("Forced second UI refresh on next frame");
    }

    public void AddItem(ItemData itemData, int quantity)
    {
        if (itemData == null)
        {
            Debug.LogError("Cannot add null ItemData to inventory");
            return;
        }

        if (quantity <= 0)
        {
            Debug.LogWarning("Cannot add zero or negative quantity");
            return;
        }

        // Update internal dictionary
        if (inventory.ContainsKey(itemData))
        {
            inventory[itemData] += quantity;
        }
        else
        {
            inventory[itemData] = quantity;
        }

        // Update UI only if inventory is currently open
        if (menuActive)
        {
            UpdateInventoryUI();
        }

        // Fire event
        OnItemAdded?.Invoke(itemData, quantity);

        Debug.Log($"Added {quantity}x {itemData.itemName}. Total: {inventory[itemData]}");
    }

    public bool RemoveItem(ItemData itemData, int quantity)
    {
        if (itemData == null || !inventory.ContainsKey(itemData))
        {
            return false;
        }

        if (inventory[itemData] >= quantity)
        {
            inventory[itemData] -= quantity;

            // Remove from dictionary if quantity reaches 0
            if (inventory[itemData] <= 0)
            {
                inventory.Remove(itemData);
            }

            // Update UI only if inventory is currently open
            if (menuActive)
            {
                UpdateInventoryUI();
            }

            // Fire event
            OnItemRemoved?.Invoke(itemData, quantity);

            return true;
        }

        return false;
    }

    public bool HasItem(ItemData itemData, int quantity)
    {
        if (itemData == null || !inventory.ContainsKey(itemData))
        {
            return false;
        }

        return inventory[itemData] >= quantity;
    }

    public int GetItemQuantity(ItemData itemData)
    {
        if (itemData == null || !inventory.ContainsKey(itemData))
        {
            return 0;
        }

        return inventory[itemData];
    }

    private void UpdateInventoryUI()
    {
        // Debug.Log("UpdateInventoryUI called");
        
        if (itemSlots == null || itemSlots.Length == 0)
        {
            Debug.LogError("Item Slots array is not assigned or is empty in InventoryManager! Please assign ItemSlot GameObjects in the Inspector.");
            return;
        }

        // Debug.Log($"Item Slots array has {itemSlots.Length} slots");

        // Clear all slots first
        foreach (ItemSlot slot in itemSlots)
        {
            if (slot == null)
            {
                Debug.LogError("One of the Item Slots in the array is NULL! Check the InventoryManager Inspector and make sure all slots are assigned.");
                continue;
            }
            
            // Make sure the slot GameObject is active
            if (!slot.gameObject.activeSelf)
            {
                Debug.LogWarning($"ItemSlot {slot.gameObject.name} was inactive, activating it now");
                slot.gameObject.SetActive(true);
            }
            
            slot.ClearSlot();
        }

        // Fill slots with current inventory
        int slotIndex = 0;
        foreach (var kvp in inventory)
        {
            if (slotIndex >= itemSlots.Length)
            {
                Debug.LogWarning("Not enough item slots to display all inventory items!");
                break;
            }

            if (itemSlots[slotIndex] != null)
            {
                // Make absolutely sure the slot is active
                itemSlots[slotIndex].gameObject.SetActive(true);
                
                // Debug.Log($"Setting slot {slotIndex} with {kvp.Key.itemName} x{kvp.Value}, sprite: {kvp.Key.itemSprite}");
                itemSlots[slotIndex].SetItem(kvp.Key.itemName, kvp.Value, kvp.Key.itemSprite);
            }
            slotIndex++;
        }
        
        // Debug.Log($"Updated {slotIndex} slots with inventory items");
    }

    public void DeselectAllSlots()
    {
        foreach (ItemSlot slot in itemSlots)
        {
            slot.Deselect();
        }
    }
}