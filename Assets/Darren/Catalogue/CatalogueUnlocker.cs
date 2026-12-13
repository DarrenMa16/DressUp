using System;
using Ink.Runtime;
using UnityEngine;

public class CatalogueUnlocker : MonoBehaviour
{
    private struct CatalogueEntry
    {
        public string variableName;
        public House house;

        public CatalogueEntry(string variableName, House house)
        {
            this.variableName = variableName;
            this.house = house;
        }
    }

    // Ink variable name -> house
    private static readonly CatalogueEntry[] entries =
    {
        new CatalogueEntry("moomoo_catalogue",    House.MooMoo),
        new CatalogueEntry("vespera_catalogue",   House.Vespera),
        new CatalogueEntry("splain_catalogue",    House.Splain),
        new CatalogueEntry("seduisant_catalogue", House.Seduisant),
        new CatalogueEntry("bellaire_catalogue",   House.Bellaire),   // spelling differs on purpose
    };

    private Story story;

    // Call this whenever you create or load a Story
    public void Bind(Story newStory)
    {
        Debug.Log("Binding CatalogueUnlocker to story");
        Unbind();
        story = newStory;

        for (int i = 0; i < entries.Length; i++)
        {
            string name = entries[i].variableName;

            if (!story.variablesState.GlobalVariableExistsWithName(name))
            {
                Debug.LogWarning($"Ink variable '{name}' not found. Did you declare it with VAR?");
                continue;
            }

            //Only unlock starting value
            //Fresh story defaults to false so must not re-lock a house unlocked in earlier call
            if(Convert.ToBoolean(story.variablesState[name]))
                Apply(name, true);

            story.ObserveVariable(name, OnVariableChanged); // future changes
        }
    }

    private void OnVariableChanged(string name, object value)
    {
        Apply(name, value);
    }

    private void Apply(string name, object value)
    {
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].variableName != name) continue;

            bool unlocked = Convert.ToBoolean(value);

            if(ClosetManager.Instance != null)
            {
                ClosetManager.Instance.SetHouseUnlocked(entries[i].house, unlocked);
            }
            else
            {
                CatalogueState.Set(entries[i].house, unlocked);
            }

            return;
        }
    }

    public static void UnlockAllHouses()
    {
        for(int i = 0; i < entries.Length; i++)
        {
            if(ClosetManager.Instance != null)
            {
                ClosetManager.Instance.SetHouseUnlocked(entries[i].house, true);
            }
        }
    }

    public static void LockAllHouses(){

        CatalogueState.ResetState();

        if(ClosetManager.Instance != null)
        {
            for(int i = 0; i < entries.Length; i++)
            {
                ClosetManager.Instance.SetHouseUnlocked(entries[i].house, false);
            }
        }


    }

    private void Unbind()
    {
        if (story == null) return;

        for (int i = 0; i < entries.Length; i++)
            story.RemoveVariableObserver(OnVariableChanged, entries[i].variableName);

        story = null;
    }

    void OnDestroy()
    {
        Unbind();
    }
}