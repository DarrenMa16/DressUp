using UnityEngine;

// Holds every number from one scored outfit, so a UI panel can display them
public class ScoreBreakdown
{
    [Header("Reference")]
    public ThemeData theme;
    public ScoreTier tier;

    // Which stats were primary, secondary and tertiary (for labels and icons)
    public Stats primaryStat;
    public Stats secondaryStat;
    public Stats tertiaryStat;

    public float clothingScore;
    public float primaryScore;
    public float secondaryScore;
    public float tertiaryScore;
    public float baseScore;

    public float themeMatch;    // 0 to 1
    public float themeBonus;    // 0.085 means +8.5%
    public float totalBonus;

    public float finalScore;
}
