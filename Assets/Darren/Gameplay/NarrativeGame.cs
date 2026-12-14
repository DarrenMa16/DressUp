using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;

public class NarrativeGame : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] public ClosetManager closetManager;
    [SerializeField] public MoneyDisplay moneyDisplay;
    [SerializeField] public ShopManager shopManager;
   // [SerializeField] public SoundManager soundManager;
    [SerializeField] private List<ThemeData> themes = new List<ThemeData>();
    [SerializeField] private ScoreTierData tierData;

    //C# Events
    //Create the Notice Boards -> will broadcast when Invoke is called
    public event Action<ThemeData> OnThemeChosen;
    public event Action<ScoreBreakdown> OnOutfitScored;
    public ThemeData CurrentTheme { get; private set; }
    public ScoreBreakdown LastScore { get; private set; }

    void Start()
    {
        StartRound();
        closetManager.RefreshUI();
        closetManager.ResetScroll();
    }

    public void StartRound()
    {
        PickRandomTheme();

        //Put here for now
        //Whenever you refresh the theme it will remove all clothing equipped
        closetManager.UnequipAll();
    }

    public void EndRound()
    {
        closetManager.UnequipAll();
    }

    public void ConfirmOutfit()
    {
        //Make a list and fill it with all the currently equipped items
        List<Clothing> outfit = ClosetManager.Instance.GetEquippedItems();
        
        //Nothing worn -> don't score it
        if(outfit.Count == 0) {
            Debug.Log("Wear something before confirming!");
            moneyDisplay.WearClothes_ShowPopup();
            return;
        }

        //Check Price
        if (!shopManager.CanAffordOutfit())
        {
            moneyDisplay.InsufficientFund_ShowPopup();
            return;
        }

        shopManager.PayForOutfit();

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

        //Scoring
        var outfitStats = ScoreCalculator.GetOutfitStats(outfit);

        ScoreBreakdown score = new ScoreBreakdown();
        score.theme = CurrentTheme;

        //Which stats the theme asks for
        score.primaryStat = CurrentTheme.StatEntries[0].stat;
        score.secondaryStat = CurrentTheme.StatEntries[1].stat;
        score.tertiaryStat = CurrentTheme.StatEntries[2].stat;

        //Base score
        score.clothingScore = ScoreCalculator.CalculateClothingScore(outfit);
        score.primaryScore = ScoreCalculator.CalculateThemeAttributeScore(outfitStats, CurrentTheme, 0, ScoreCalculator.primaryMax);
        score.secondaryScore = ScoreCalculator.CalculateThemeAttributeScore(outfitStats, CurrentTheme, 1, ScoreCalculator.secondaryMax);
        score.tertiaryScore = ScoreCalculator.CalculateThemeAttributeScore(outfitStats, CurrentTheme, 2, ScoreCalculator.tertiaryMax);
        score.baseScore = score.clothingScore + score.primaryScore + score.secondaryScore + score.tertiaryScore;

        //Bonus
        score.themeMatch = ScoreCalculator.CalculateThemeMatch(outfitStats, CurrentTheme);
        score.themeBonus = ScoreCalculator.CalculateThemeBonus(score.themeMatch);
        score.totalBonus = score.themeBonus; //Add on other bonuses later

        //Final score
        //Get the final score + tier it belongs to
        score.finalScore = ScoreCalculator.CalculateFinalScore(score.baseScore, score.totalBonus);
        score.tier = tierData.GetTier(score.finalScore);

     //   Debug.Log("ConfirmOutfit was called");

        // saving score
        if(GameProgressSave.Instance != null)
        {

            string sceneName = SceneManager.GetActiveScene().name;

            if(sceneName == "3_Dressup_1")
            {
                GameProgressSave.Instance.SetLevel1Score(score.finalScore);
            }
            else if(sceneName == "3_Dressup_2")
            {
                GameProgressSave.Instance.SetLevel2Score(score.finalScore);
            }
        }

        Debug.Log($"TOTAL SCORE: {score.finalScore} TIER: {score.tier.tierName}");

        //Temporary Sound Placement
        // if (ScoreCalculator.GoodScore(score.finalScore))
        // {
        //     soundManager.PlayGoodScore();
        // }
        // else
        // {
        //     soundManager.PlayBadScore();
        // }


        //Hand the numbers to the UI
        LastScore = score;
        OnOutfitScored?.Invoke(score);

        if(SoundManager.Instance != null)
        {
            if (ScoreCalculator.GoodScore(score.finalScore))
            {
                SoundManager.Instance.PlayGoodScore();
            }
            else
            {
                SoundManager.Instance.PlayBadScore();
            }
        }

        //Last Step - Start Next Round
        //StartRound();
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
