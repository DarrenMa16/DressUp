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

    void Start()
    {
        StartRound();
    }

    public void StartRound()
    {
        PickRandomTheme();

        //Put here for now
        //Whenever you refresh the theme it will remove all clothing equipped
        closetManager.UnequipAll();
    }

    public void ConfirmOutfit()
    {
        //Ensure there is a theme
        if (CurrentTheme == null)
        {
            Debug.LogWarning("No theme has been chosen yet!");
            return;
        }

        //Make a list and fill it with all the currently equipped items
        List<Clothing> outfit = ClosetManager.Instance.GetEquippedItems();
        
        //Nothing worn -> don't score it
        if(outfit.Count == 0) {
            Debug.Log("Wear something before confirming!");
            return;
        }

        //Theme Matching
        var outfitStats = ScoreCalculator.GetOutfitStats(outfit);
        var outfitShares = ScoreCalculator.Normalise(outfitStats);
        var themeShares = ScoreCalculator.Normalise(CurrentTheme.stats);
        float themeMatch = ScoreCalculator.DistributionMatch(outfitShares, themeShares);

        //Clothing Score
        float clothingPoints = ScoreCalculator.CalculateClothingPoints(outfit);
        float clothingScore = clothingPoints / 100f * 40f;

        //Return the score
        Debug.Log($"Theme match: {themeMatch * 100f:0}%");
        Debug.Log($"Clothing points: {clothingPoints}, clothing score: {clothingScore}");

        //Last Step - Start Next Round
        StartRound();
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
