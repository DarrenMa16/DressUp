using UnityEngine;
using UnityEngine.UI;

public class TabButton : MonoBehaviour
{
    [SerializeField] private ClothingType clothingType;
    [SerializeField] private GameObject selectedIndicator;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnClicked);
    }

    void Start()
    {
        var manager = ClosetManager.Instance;
        
        if(manager == null) return;

        //Event Lists
        //Add this method to the list
        manager.OnTabChanged += HandleTabChanged;
        //Remove the method from the list
        HandleTabChanged(manager.CurrentTab);
    }
    void OnDestroy()
    {
        if (ClosetManager.Instance != null)
            ClosetManager.Instance.OnTabChanged -= HandleTabChanged;
    }

    private void OnClicked()
    {
        if (ClosetManager.Instance != null)
            ClosetManager.Instance.SetTab(clothingType);
    }

    private void HandleTabChanged(ClothingType activeTab)
    {
        if (selectedIndicator != null)
            selectedIndicator.SetActive(activeTab == clothingType);
    }
}
