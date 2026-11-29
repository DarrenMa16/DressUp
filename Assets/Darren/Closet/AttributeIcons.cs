using UnityEngine;

public class AttributeIcons : MonoBehaviour
{
    [Header("Stat Icons")]
    [SerializeField] private Sprite cuteIcon;
    [SerializeField] private Sprite cuntyIcon;
    [SerializeField] private Sprite darkIcon;
    [SerializeField] private Sprite simpleIcon;
    [SerializeField] private Sprite glamourousIcon;

    //Picks the icon that matches the stat attribute
    public Sprite GetStatIcon(Stats stat)
    {
        switch (stat)
        {
            case Stats.Cute: return cuteIcon;
            case Stats.Cunty: return cuntyIcon;
            case Stats.Dark: return darkIcon;
            case Stats.Simple: return simpleIcon;
            case Stats.Glamourous: return glamourousIcon;
            default: return null;
        }
    }
}
