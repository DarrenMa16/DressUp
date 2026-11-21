using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IPointerClickHandler
{
    [Header("UI References")]
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private Image itemImage;
    [SerializeField] private GameObject selectedShader;

    [Header("Empty Slot Sprite")]
    [SerializeField] private Sprite emptySprite;

    private string itemName;
    private int quantity;
    private Sprite itemSprite;
    private bool hasItem;
    private bool isSelected;

    void Start()
    {
        ClearSlot();
    }

    public void SetItem(string name, int qty, Sprite sprite)
    {
        // Debug.Log($"ItemSlot.SetItem called on {gameObject.name}: name={name}, qty={qty}, sprite={(sprite != null ? sprite.name : "NULL")}");
        
        if (sprite == null)
        {
            Debug.LogError($"Trying to set NULL sprite on {gameObject.name}! Item name: {name}");
            return;
        }

        itemName = name;
        quantity = qty;
        itemSprite = sprite;
        hasItem = true;

        // Update UI
        if (itemImage != null)
        {
            itemImage.gameObject.SetActive(true); // Make sure it's active
            itemImage.sprite = sprite;
            itemImage.enabled = true;
            itemImage.color = Color.white;
            
            // Force Canvas to rebuild
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(itemImage.GetComponent<RectTransform>());
            
            // Debug.Log($"ItemImage on {gameObject.name}: enabled={itemImage.enabled}, sprite={itemImage.sprite.name}, color={itemImage.color}, active={itemImage.gameObject.activeSelf}");
        }
        else
        {
            Debug.LogError($"Item Image component is not assigned on {gameObject.name}! Please assign it in the Inspector.");
            return;
        }
        
        if (quantityText != null)
        {
            quantityText.gameObject.SetActive(true); // Make sure it's active
            quantityText.text = qty.ToString();
            quantityText.enabled = true;
            // Debug.Log($"QuantityText on {gameObject.name}: text={quantityText.text}, enabled={quantityText.enabled}, active={quantityText.gameObject.activeSelf}");
        }
        else
        {
            Debug.LogError($"Quantity Text component is not assigned on {gameObject.name}! Please assign it in the Inspector.");
        }
    }

    public void ClearSlot()
    {
        itemName = "";
        quantity = 0;
        itemSprite = null;
        hasItem = false;

        // Update UI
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
        
        if (quantityText != null)
        {
            quantityText.text = "";
            quantityText.enabled = false;
        }

        Deselect();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!hasItem) return;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OnLeftClick();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            OnRightClick();
        }
    }

    private void OnLeftClick()
    {
        // Deselect all other slots first
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.DeselectAllSlots();
        }

        // Select this slot
        Select();
    }

    private void OnRightClick()
    {
        // Can be used for quick actions, split stacks, etc.
        Debug.Log($"Right clicked on {itemName}");
    }

    public void Select()
    {
        isSelected = true;
        if (selectedShader != null)
        {
            selectedShader.SetActive(true);
        }
    }

    public void Deselect()
    {
        isSelected = false;
        if (selectedShader != null)
        {
            selectedShader.SetActive(false);
        }
    }

    public bool HasItem() => hasItem;
    public bool IsSelected() => isSelected;
    public string GetItemName() => itemName;
    public int GetQuantity() => quantity;
}