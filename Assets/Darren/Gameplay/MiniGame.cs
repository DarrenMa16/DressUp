using UnityEngine;
using System.Collections.Generic;
using System;

public class MiniGame : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] public ClosetManager closetManager;

    [SerializeField] private List<ThemeData> themes = new List<ThemeData>();
    public ThemeData CurrentTheme { get; private set; }
    public event Action<ThemeData> OnThemeChosen;

    public void StartRound()
    {
        PickRandomTheme();

        //Put here for now
        //Whenever you refresh the theme it will remove all clothing equipped
        closetManager.UnequipAll();
    }

    public void ConfirmOutfit()
    {
        //Refuse to continue unless all slots are filled
        //1 of Each Item & 2/3 Accessory Slots

        Debug.Log("Outfit Confirmed");
        
        //Return the score
        Debug.Log("");
    }

    private void PickRandomTheme()
    {
        ThemeData newTheme;

        do
        {
            newTheme = themes[UnityEngine.Random.Range(0, themes.Count)];
        }
        while(newTheme == CurrentTheme && themes.Count > 1);

        CurrentTheme = newTheme;
        OnThemeChosen?.Invoke(CurrentTheme);
    }
}
