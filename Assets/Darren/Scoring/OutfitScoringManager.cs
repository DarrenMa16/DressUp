using UnityEngine;
using System.Collections.Generic;
using System;

public class OutfitScoringManager : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] public ClosetManager closetManager;

    [Header("Scoring")]
    float totalScore = 0f;
    private Dictionary<Stats, float> GetOutfitStats = new Dictionary<Stats, float>();

    //Collect all selected Clothing Items & Calculate the Clothing Points


    //Calculate the total score for a specific stat type

    //Calculate Combined Attributes

    //Calculate Theme Match

    // -- Bonus Points -- //
    // Fame Bonus

    //Calculate Final Score
}
