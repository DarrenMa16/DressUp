using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public struct HouseIconEntry
{
    public House house;
    public Sprite icon;
}

[CreateAssetMenu(fileName = "HouseIconLibrary", menuName = "Scriptable Objects/HouseIconLibrary")]
public class HouseIconLibrary : ScriptableObject
{
    [SerializeField] private List<HouseIconEntry> entries = new List<HouseIconEntry>();

    private Dictionary<House, Sprite> lookup;

    public Sprite GetIcon(House house)
    {
        //Create new dictionary if it doesnt exist already
        if(lookup == null)
        {
            //New Dictionary
            lookup = new Dictionary<House, Sprite>();

            for(int i = 0; i < entries.Count; i++)
            {
                //Add to dictionary
                lookup[entries[i].house] = entries[i].icon;
            }
        }
        //Return dictionary value for the house
        if(lookup.TryGetValue(house, out var sprite) == sprite)
        {
            return sprite;
        }
        else
        {
            Debug.LogWarning($"No icon found for house: {house}");
            return null;
        }
    }

    private void OnValidate()
    {
        lookup = null;
    }
}
