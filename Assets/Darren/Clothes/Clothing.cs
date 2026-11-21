using System;
using UnityEngine;
using System.Collections.Generic;

public enum ClothingType { Tops, Bottoms, Shoes, Hair_Access, Neck_Access, Face_Access }
public enum Style { Gothic_Lolita, Y2K, Alt, Basic, Street, Gothic, Formal, Ball, Princess }
public enum Stats { Cute, Cunty, Dark, Simple, Glamorous }

[Serializable]
public struct StatEntry
{
    public Stats stat;
    public float value;
}

[CreateAssetMenu(fileName = "ClothingData", menuName = "Scriptable Objects/ClothingData")]
public class Clothing : ScriptableObject
{
    [Header("Name & Description")]
    public string itemName;
    [TextArea(3, 6)]
    [SerializeField] public string itemDescription;

    [Header("Category & Style")]
    public ClothingType clothingType;
    public Style style;

    [Header("Stats")]
    [SerializeField] private List<StatEntry> statEntries = new List<StatEntry>();

    private Dictionary<Stats, float> statsDictionary;

    public Dictionary<Stats, float> stats
    {
        get
        {
            //Create new dictionary if it doesnt exist already
            if(statsDictionary == null)
            {
                //New Dictionary
                statsDictionary = new Dictionary<Stats, float>();

                //Will skip this later when dictionary is initialized
                foreach(var entry in statEntries)
                {
                    statsDictionary[entry.stat] = entry.value;
                }

            }
            //Return dictionary
            return statsDictionary;
        }
    }

    [Header("Assets")]
    public Sprite icon;
    public GameObject itemModel;
}
