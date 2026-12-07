using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class ScoreTier
{
    public string tierName;
    public float minScore;
    //public float followerChange;

    [TextArea(2, 4)] public string message;
}

[CreateAssetMenu(fileName = "ScoreTierData", menuName = "Scriptable Objects/ScoreTierData")]
public class ScoreTierData : ScriptableObject
{
    //Enter the tiers from highest min score to lowest
    [SerializeField] private List<ScoreTier> tiers = new List<ScoreTier>();

    //Find tiers for a score
    public ScoreTier GetTier(float score)
    {
        //List has no tiers
        if(tiers.Count == 0)
            return null;
        
        for(int i = 0; i < tiers.Count; i++)
        {
            //Find the tier with the minScore that the score is closest to
            //In this iteration -> List needs to be in order
            if(score >= tiers[i].minScore) return tiers[i];
        }

        //Below every tier -> use the lowest tier
        return tiers[tiers.Count - 1];
    }
}
