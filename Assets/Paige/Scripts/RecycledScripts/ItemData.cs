using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    [Header("Item Info")]
    public string itemName;
    public Sprite itemSprite;
    
    [Header("Optional")]
    [TextArea(3, 5)]
    public string description;
}
