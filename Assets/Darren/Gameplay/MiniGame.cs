using UnityEngine;
using System.Collections.Generic;
using System;

public class MiniGame : MonoBehaviour
{
    [SerializeField] private List<ThemeData> themes = new List<ThemeData>();
    public ThemeData CurrentTheme { get; private set; }
    public event Action<ThemeData> OnThemeChosen;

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
