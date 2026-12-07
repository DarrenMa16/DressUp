using System.Collections.Generic;
using System;
using UnityEngine;

public static class CatalogueState
{
    private static readonly HashSet<House> unlockedHouses = new HashSet<House>();

    public static bool IsUnlocked(House house)
    {
        return house == House.Base || unlockedHouses.Contains(house);
    }

    public static bool Set(House house, bool value)
    {
        if(house == House.Base) return false;

        bool changed = value ? unlockedHouses.Add(house) : unlockedHouses.Remove(house);
        if(changed)
            Debug.Log($"CatalogueState: House {house} is now {(value ? "unlocked" : "locked")}.");
        else
            Debug.Log($"[CatalogueState] {house} set to {(value ? "UNLOCKED" : "LOCKED")} but it was already that way (no change).");

        LogState();

        return value ? unlockedHouses.Add(house) : unlockedHouses.Remove(house);
    }

    public static void LogState()
    {
        House[] houses = (House[])Enum.GetValues(typeof(House));
        string result = "[CatalogueState] ";

        for (int i = 0; i < houses.Length; i++)
        {
            result += $"{houses[i]}={(IsUnlocked(houses[i]) ? "unlocked" : "locked")}";
            if (i < houses.Length - 1) result += ", ";
        }

        Debug.Log(result);
    }

    //Reset everytime we Play
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        unlockedHouses.Clear();
    }
}