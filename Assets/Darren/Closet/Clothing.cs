using System;
using UnityEngine;
using System.Collections.Generic;

public enum ClothingType { Hair, Tops, Bottoms, Shoes, HeadAccess, FaceAccess, NeckAccess , Dress, Makeup}
public enum FeetType { None, Heel, Flat }
public enum Stats { Cute, Cunty, Dark, Simple, Glamourous }
public enum House { Base, Seduisant, Bellaire, Vespera, Splain, MooMoo }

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

    [Header("Category")]
    public ClothingType clothingType;
    public FeetType feetType;

    [Header("House")]
    public House house;

    [Header("Item Status")]
    public bool itemOwned;
    public bool itemUnlocked;

    [Header("Item Cost")]
    public float itemCost;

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
    public Material makeupFaceMaterial;
    public Material makeupEyeMaterial;
}
