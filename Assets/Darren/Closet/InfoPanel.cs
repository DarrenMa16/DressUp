using UnityEngine;
using TMPro;

public class InfoPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;

    [Header("Empty State")]
    [SerializeField] private string emptyName = "";
    [SerializeField, TextArea] private string emptyDescription = "Select an item to see its details.";

    void Start()
    {
        if(ClosetManager.Instance == null) return;

        ClosetManager.Instance.OnItemSelected += ShowItem;
        ClosetManager.Instance.OnTabChanged += HandleTabChanged;

        Clear();
    }

    void OnDestroy()
    {
        if(ClosetManager.Instance == null) return;

        ClosetManager.Instance.OnItemSelected -= ShowItem;
        ClosetManager.Instance.OnTabChanged -= HandleTabChanged;
    }

    private void ShowItem(Clothing item)
    {
        nameText.text = item.itemName;
        descriptionText.text = item.itemDescription;
    }

    private void HandleTabChanged(ClothingType _) => Clear();

    private void Clear()
    {
        nameText.text = emptyName;
        descriptionText.text = emptyDescription;
    }
}
