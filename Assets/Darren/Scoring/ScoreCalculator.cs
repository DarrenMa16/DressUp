using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ScoreCalculator
{
    [Header("Score Breakdown")]
    public const float maxStatTotal = 100f;
    public const float clothingMax = 45f;
    public const float primaryMax = 25f;
    public const float secondaryMax = 15f;
    public const float tertiaryMax = 5f;
    public const float themeBonusMax = 0.10f;
    public const float baseBonus = 0.20f;
    public const float houseBonusTwoPiece = 0.10f;
    public const float houseBonusFull = 0.15f;

    [Header("Score Tier Variables")]
    public const float goodScoreMin = 70;

    [Header("Clothing Item Max Stats")]
    private const float topsMax = 30f;
    private const float bottomsMax = 30f;
    private const float dressMax = 60f;
    private const float shoesMax = 20f;
    private const float hairMax = 10f;
    private const float headAccessMax = 5f;
    private const float neckAccessMax = 5f;
    private const float faceAccessMax = 5f;
    private const float makeupMax = 5f;

    //Get Outfit Stats
        //Adds up each stat across every worn item
    public static Dictionary<Stats, float> GetOutfitStats(List<Clothing> outfit)
    {
        //Running tally of each stat across the outfit
            //Cute, Cunty, Dark, Simple, Glam
            //Keeps the value of each
        Dictionary<Stats, float> totals = new Dictionary<Stats, float>();

        //For loop to add all clothing items from Dictionary to List
        for(int i = 0; i < outfit.Count; i++)
        {
            //Put every clothing item into the outfit list
            Clothing item = outfit[i];

            //Dictionary can't be read by position so copy everything into a list
            List<Stats> statList = new List<Stats>(item.stats.Keys);

            //Copy all stats from Dictionary to statList
            for(int j = 0; j < statList.Count; j++)
            {
                Stats stat = statList[j];
                float value = item.stats[stat];

                //Already seen this stat on an earlier piece?
                //Add to it
                if (totals.ContainsKey(stat))
                    totals[stat] += value;
                
                //Have not seen this stat yet?
                //Make the value of the stat the item's stat value
                else
                    totals[stat] = value;
            }
        }


        return totals;
    }

    //Normalise
        //Turn those totals into shares that add up to 1
        //Returns an empty result when the total is 0
        //Stops an empty outfit from dividing by 0
        //Eg. Cute 12, Cunty 20 => Cute 0.375, Cunty 0.625
    public static Dictionary<Stats, float> Normalise(Dictionary<Stats, float> values)
    {
        //Make new empty dictionary that maps each stat to its share of the total
        Dictionary<Stats, float> shares = new Dictionary<Stats, float>();
        
        //Put everything from Dictionary into a List
        List<Stats> statList = new List<Stats>(values.Keys);

        float total = 0f;
        for(int i = 0; i < statList.Count; i++)
            total += values[statList[i]];

        //Nothing to divide if it's an empty outfit
        if(total <= 0f)
            return shares;
        
        for(int i = 0; i < values.Count; i++)
        {
            Stats stat = statList[i];
            shares[stat] = values[stat] / total;
        }

        return shares;
    }
    
    //Distribution Match
        //Theme Match Formula: 1 - (sum of |difference|) / 2
        //Loops over every stat in the enum & treats a stat missing as 0
    public static float DistributionMatch(Dictionary<Stats, float> a, Dictionary<Stats, float> b)
    {
        //1 side empty -> nothing to compare
        if(a.Count == 0 || b.Count == 0)
            return 0f;
        
        //Every attribute in the game
        //Stats[] allStats = { Stats.Cute, Stats.Cunty, Stats.Dark, Stats.Simple, Stats.Glamorous };
        Stats[] allStats = (Stats[])Enum.GetValues(typeof(Stats));

        float totalDifference = 0f;

        for(int i = 0; i < allStats.Length; i++)
        {
            Stats stat = allStats[i];

            //Attribute missing from a mix counts as 0
            float aShare = 0f;
            float bShare = 0f;

            if(a.ContainsKey(stat)) aShare = a[stat];
            if(b.ContainsKey(stat)) bShare = b[stat];

            totalDifference += Mathf.Abs(aShare - bShare);
        }

        return 1f - totalDifference / 2f;
    }

    //Clothing Score
        //Clothing Score = (Earned Clothing Points / 100) * 40
    public static float CalculateClothingPoints(List<Clothing> outfit)
    {
        float points = 0f;

        //Loop through the outfit
        for(int i = 0; i < outfit.Count; i++)
        {
            Clothing item = outfit[i];

            //Add up all this pieces' stats
            float itemTotal = 0f;
            List<Stats> statList = new List<Stats>(item.stats.Keys);

            for(int j = 0; j < statList.Count; j++)
            {
                itemTotal += item.stats[statList[j]];
            }

            //Piece can't earn more than its category's maximum
            //Just in case a piece's base stat is higher than its max
            float categoryMax = GetCategoryMax(item.clothingType);
            points += Mathf.Min(itemTotal, categoryMax);
        }

        return points;
    }
    private static float GetCategoryMax(ClothingType type)
    {
        switch (type)
        {
            case ClothingType.Hair: return hairMax;
            case ClothingType.Tops: return topsMax;
            case ClothingType.Bottoms: return bottomsMax;
            case ClothingType.Dress: return dressMax;
            case ClothingType.Shoes: return shoesMax;
            case ClothingType.HeadAccess: return headAccessMax;
            case ClothingType.FaceAccess: return faceAccessMax;
            case ClothingType.NeckAccess: return neckAccessMax;
            case ClothingType.Makeup: return makeupMax;
            default: return 0f;
        }
    }

    //Client Request
    // DO LATER

    //How well outfit meets one of the client's targets, out of maxPoints
    public static float AttributeScore(Dictionary<Stats, float> outfitStats, Stats stat, float target, float maxPoints)
    {
        //Client didn't ask for any stats here so give full marks
        if(target <= 0f)
            return maxPoints;
        
        //How much of this stat does the outfit have?
        float amount = 0f;

        if(outfitStats.ContainsKey(stat))
            amount = outfitStats[stat];
        
        //Min(amount / target, 1) * max points
        return Mathf.Min(amount / target, 1f) * maxPoints;
    }

    //Clothing Score
        //Out of 40
    public static float CalculateClothingScore(List<Clothing> outfit)
    {
        float points = CalculateClothingPoints(outfit);
        return points / maxStatTotal * clothingMax;
    }

    //Theme Attribute Score
        //Pos 0 = Primary
        //Pos 1 = Secondary
        //Pos 2 = Tertiary
    public static float CalculateThemeAttributeScore(Dictionary<Stats, float> outfitStats, ThemeData theme, int position, float maxPoints)
    {
        //Add a check here to default an empty value to 0f
        if(theme == null || position >= theme.StatEntries.Count)
            return 0f;

        Dictionary<Stats, float> themeShares = Normalise(theme.stats);
        Stats stat = theme.StatEntries[position].stat;

        //Safe Lookup -> Defaults to 0 if stat is missing
        themeShares.TryGetValue(stat, out float share);

        //Target - theme's share of this stat out of the outfits' max stat total
        float target = themeShares[stat] * maxStatTotal;

        return AttributeScore(outfitStats, stat, target, maxPoints);
    }

    //Theme Match
        //How closely the outfit's mix matches the theme's mix from 0 to 1
    public static float CalculateThemeMatch(Dictionary<Stats, float> outfitStats, ThemeData theme)
    {
        Dictionary<Stats, float> outfitShares = Normalise(outfitStats);
        Dictionary<Stats, float> themeShares = Normalise(theme.stats);

        return DistributionMatch(outfitShares, themeShares);
    }

    //Theme Bonus
    public static float CalculateThemeBonus(float themeMatch)
    {
        return themeMatch * themeBonusMax;
    }

    //Base Collection Bonus
    public static float BaseCollectionBonus()
    {
        List<Clothing> equipped = ClosetManager.Instance.GetEquippedItems();
        
        for(int i = 0; i < equipped.Count; i++)
        {
            if(equipped[i].house != House.Base)
            {
                return 0f;
            }
        }

        return baseBonus;
    }

    //House Colleciton Bonus
    public static float HouseBonus()
    {
        List<Clothing> equipped = ClosetManager.Instance.GetEquippedItems();

        for(int i = 0; i < equipped.Count; i++)
        {
            switch (equipped[i].house)
            {
                case House.Seduisant:
                    break;
                
                case House.Bellaire:
                    break;
                
                case House.Vespera:
                    break;
                
                case House.Splain:
                    break;
                
                case House.MooMoo:
                    break;
            }

            if(equipped[i].house == House.Seduisant)
            {
                return 0f;
            }
        }
        return 0f;
    }

     //Total Scoring
        //Base Score = Clothing Score + Primary Score + Secondary Score + Tertiary Score
    public static float CalculateFinalScore(float baseScore, float totalBonus)
    {
        return Mathf.Round(baseScore * (1f + totalBonus));
    }

    //Good or Bad Score
    public static bool GoodScore(float finalScore)
    {
        if(finalScore >= goodScoreMin)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
