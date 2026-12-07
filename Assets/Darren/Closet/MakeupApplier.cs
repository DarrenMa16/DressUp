using UnityEngine;

public class MakeupApplier : MonoBehaviour
{
    [SerializeField] private Renderer faceRenderer;
    [SerializeField] private int faceIndex = 0;

    private Material defaultFace;

    void Awake()
    {
        // Remember the bare-face material so "no makeup" can restore it
        defaultFace = faceRenderer.sharedMaterials[faceIndex];
    }

    void Start()
    {
        ClosetManager.Instance.OnItemEquipped += HandleEquipped;
        ClosetManager.Instance.OnItemUnequipped += HandleUnequipped;
        Refresh();
    }

    void OnDestroy()
    {
        if (ClosetManager.Instance == null) return;
        ClosetManager.Instance.OnItemEquipped -= HandleEquipped;
        ClosetManager.Instance.OnItemUnequipped -= HandleUnequipped;
    }

    private void HandleEquipped(Clothing item)
    {
        if (item.clothingType != ClothingType.Makeup) return;
        Refresh();
    }

    private void HandleUnequipped(Clothing item)
    {
        if (item.clothingType != ClothingType.Makeup) return;
        Refresh();
    }

    private void Refresh()
    {
        Clothing makeup = ClosetManager.Instance.GetEquipped(ClothingType.Makeup);
        Material face;

        if(makeup != null && makeup.makeupFaceMaterial != null)
        {
            face = makeup.makeupFaceMaterial;
        }
        else
        {
            face = defaultFace;
        }

        // Copy the array, change one slot, assign it back
        Material[] mats = faceRenderer.sharedMaterials;
        mats[faceIndex] = face;
        faceRenderer.sharedMaterials = mats;
    }
}