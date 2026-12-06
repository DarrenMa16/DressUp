using UnityEngine;

public class MakeupApplier : MonoBehaviour
{
    [SerializeField] private Renderer faceRenderer;
    [SerializeField] private int materialIndex = 0;
    [SerializeField] private string textureProperty = "_Texture2D";

    private int textId;
    private MaterialPropertyBlock block;

    void Awake()
    {
        textId = Shader.PropertyToID(textureProperty);
        block = new MaterialPropertyBlock();

        var mat = faceRenderer.sharedMaterials[materialIndex];
        if(!mat.HasProperty(textId))
        {
            Debug.LogError($"Material {mat.name} does not have a property named {textureProperty}");
        }
    }

    void Start()
    {
        if(ClosetManager.Instance == null) return;
        ClosetManager.Instance.OnItemEquipped += HandleEquipped;
        ClosetManager.Instance.OnItemUnequipped += HandleUnequipped;
    }

    void OnDestroy()
    {
        if (ClosetManager.Instance == null) return;
        ClosetManager.Instance.OnItemEquipped -= HandleEquipped;
        ClosetManager.Instance.OnItemUnequipped -= HandleUnequipped;
    }

    private void HandleEquipped(Clothing item)
    {
        Debug.Log($"Equipped: {item.itemName} ({item.clothingType})");
        if (item.clothingType != ClothingType.Makeup) return;
        Refresh();
    }

    private void HandleUnequipped(Clothing item)
    {
        Debug.Log($"Unequipped: {item.itemName} ({item.clothingType})");
        if (item.clothingType != ClothingType.Makeup) return;

        //Equip() fires Unequipped for the old item and then Equipped for the new one,
        //so this resets to bare face and the Equipped handler immediately overrides it.
        Refresh();
    }

    private void SetTexture(Texture tex)
    {
        if(tex == null)
        {
            Debug.LogWarning("Makeup texture is null, resetting to default.");
            return;
        }

        faceRenderer.GetPropertyBlock(block, materialIndex);
        block.SetTexture(textId, tex);
        faceRenderer.SetPropertyBlock(block, materialIndex);
    }

    private void ClearOverride()
    {
        faceRenderer.SetPropertyBlock(null, materialIndex);
    }
    private void Refresh()
    {
        Clothing makeup = ClosetManager.Instance.GetEquipped(ClothingType.Makeup);
        Debug.Log($"Refresh: makeup = {(makeup != null ? makeup.itemName : "none")}");

        if (makeup == null) ClearOverride();
        else SetTexture(makeup.makeupTexture);
    }
}