using UnityEngine;

public class FameManager : MonoBehaviour
{
    public FameData[] fameRanks;
    float currentBonus;

    //Get FameData based on followers count
    public FameData GetCurrentRank(int followers)
    {
        FameData currentRank = null;

        foreach (FameData rank in fameRanks)
        {
            if (followers >= rank.minimumFollowers)
            {
                currentRank = rank;
            }
            else
            {
                break; // Exit the loop if the followers count is less than the minimum for the next rank
            }
        }

        return currentRank;
    }

    //Get the Current Fame Bonus based on followers count
    public float GetCurrentBonus (int followers)
    {
        currentBonus = GetCurrentRank(followers).fameBonus;
        return currentBonus;
    }
}
