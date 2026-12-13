using UnityEngine;

public class MakeupApplier : MonoBehaviour
{
    [Header("Face")]
    [SerializeField] private Renderer faceRenderer;
    [SerializeField] private int faceIndex = 0;

    [Header("Eyes")]
    [SerializeField] private Renderer eyeRenderer;
    [SerializeField] private int eyeIndex = 0;

    private Material defaultFace;
    private Material defaultEye;

    void Awake()
    {
        // Remember the bare-face material so "no makeup" can restore it
        defaultFace = faceRenderer.sharedMaterials[faceIndex];

        if(eyeRenderer != null) defaultEye = eyeRenderer.sharedMaterials[eyeIndex];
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

        //Face
        Material face = defaultFace;
        if(makeup != null && makeup.makeupFaceMaterial != null)
            face = makeup.makeupFaceMaterial;
        
        SetMaterial(faceRenderer, faceIndex, face);

        //Eyes
        if(eyeRenderer != null)
        {
            Material eye = defaultEye;
            if(makeup != null && makeup.makeupEyeMaterial != null)
                eye = makeup.makeupEyeMaterial;
            
            SetMaterial(eyeRenderer, eyeIndex, eye);
        }
    }

    private void SetMaterial(Renderer r, int index, Material mat)
    {
        Material[] mats = r.sharedMaterials;
        mats[index] = mat;
        r.sharedMaterials = mats;
    }
}