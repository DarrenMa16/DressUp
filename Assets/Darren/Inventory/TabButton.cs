using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Outline))]
public class TabButton : MonoBehaviour
{
    [SerializeField] private ClothingType clothingType;

    [Header("Outline Settings")]
    [SerializeField] private Color outlineColour = Color.black;
    [SerializeField] private Vector2 outlineThickness = new Vector2(3f, -3f);
    private Outline tabOutline;

    // [Range(0f, 1f)]
    // //0.7 = 30% darker
    // [SerializeField] private float darkenMultiplier = 0.5f;
    // private Image buttonImage;
    // private Color originalColour;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnClicked);

        tabOutline = GetComponent<Outline>();
        if(tabOutline != null)
        {
            tabOutline.effectColor = outlineColour;
            tabOutline.effectDistance = outlineThickness;
            tabOutline.enabled = false;
        }

        // buttonImage = GetComponent<Image>();
        // if(buttonImage != null) originalColour = buttonImage.color;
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
        if(tabOutline != null)
            tabOutline.enabled = (activeTab == clothingType);

        // if(buttonImage == null) return;

        // bool isSelected = (activeTab == clothingType);

        // if (isSelected)
        // {
        //     //Darken the colour of the selected tab button
        //     buttonImage.color = new Color(
        //         originalColour.r * darkenMultiplier,
        //         originalColour.g * darkenMultiplier,
        //         originalColour.b * darkenMultiplier,
        //         originalColour.a
        //     );
        // }
        // else
        // {
        //     buttonImage.color = originalColour;
        // }

    }
}
