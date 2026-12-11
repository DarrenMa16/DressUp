using System;
using System.Collections.Generic;
using UnityEngine;

public enum Style { 
    Dark_Romance, 
    Popstar, 
    Alt, 
    Basic, 
    Street, 
    Noir, 
    Opulence, 
    Dreamy, 
    Sophisticated,
    DarkAllure
}

[CreateAssetMenu(fileName = "ThemeData", menuName = "Scriptable Objects/ThemeData")]
public class ThemeData : ScriptableObject
{
    [Header("Name & Description")]
    public Style theme;
    [TextArea(3, 6)]
    public string themeDescription;

    [Header("Theme Stats")]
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

    public List<StatEntry> StatEntries
    {
        get { return statEntries; }
    }
}
