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
            //Debug.LogWarning("No theme has been chosen yet!");
            return;
        }

        //Scoring needs 3 stats on theme
        if(CurrentTheme.StatEntries.Count < 3)
        {
            Debug.LogWarning("Theme needs 3 stats to proceed");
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

        //Attributes Score
        //Theme Stats
        Stats primaryStat = CurrentTheme.StatEntries[0].stat;
        Stats secondaryStat = CurrentTheme.StatEntries[1].stat;
        Stats tertiaryStat = CurrentTheme.StatEntries[2].stat;

        //Each taget is the theme's share of that stat
        float primaryTarget = themeShares[primaryStat] * ScoreCalculator.MaxStatTotal;
        float secondaryTarget = themeShares[secondaryStat] * ScoreCalculator.MaxStatTotal;
        float tertiaryTarget = themeShares[tertiaryStat] * ScoreCalculator.MaxStatTotal;

        float primaryScore = ScoreCalculator.AttributeScore(outfitStats, primaryStat, primaryTarget, ScoreCalculator.primaryAttributeBonus);
        float secondaryScore = ScoreCalculator.AttributeScore(outfitStats, secondaryStat, secondaryTarget, ScoreCalculator.secondaryAttributeBonus);
        float tertiaryScore = ScoreCalculator.AttributeScore(outfitStats, tertiaryStat, tertiaryTarget, ScoreCalculator.tertiaryAttributeBonus);

        //Base Score
        float baseScore = clothingScore + primaryScore + secondaryScore + tertiaryScore;

        //Bonus
        float themeBonus = themeMatch * 0.10f;
        float totalBonus = themeBonus; //Add on more when i do the other bonuses

        //Final Score
        float finalScore = Mathf.Round(baseScore * (1f + totalBonus));

        //Log the results
        Debug.Log($"--- Theme: {CurrentTheme.theme} ---");
        Debug.Log($"Clothing: {clothingScore:0.0} / 40 ({clothingPoints} points)");
        Debug.Log($"Primary ({primaryStat}): {primaryScore:0.0} / 25");
        Debug.Log($"Secondary ({secondaryStat}): {secondaryScore:0.0} / 10");
        Debug.Log($"Tertiary ({tertiaryStat}): {tertiaryScore:0.0} / 5");
        Debug.Log($"Base score: {baseScore:0.0} / 80");
        Debug.Log($"Theme match: {themeMatch * 100f:0}% -> bonus +{themeBonus * 100f:0.0}%");
        Debug.Log($"TOTAL SCORE: {finalScore}");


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
