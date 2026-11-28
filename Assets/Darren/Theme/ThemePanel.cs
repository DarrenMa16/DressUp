using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ThemePanel : MonoBehaviour
{
    [Header("Source")]
    [SerializeField] private MiniGame miniGame;

    [Header("Theme Panel")]
    [SerializeField] private TMP_Text themeNameText;
    [SerializeField] private TMP_Text mainStatText;
    [SerializeField] private TMP_Text secondaryStatText;
    [SerializeField] private TMP_Text themeDescriptionText;

    void Start()
    {
        //Listen for new themes being chosen in the MiniGame
        miniGame.OnThemeChosen += ShowTheme;

        //Theme may have been picked before we started so show it now
        if(miniGame.CurrentTheme != null) ShowTheme(miniGame.CurrentTheme);
    }

    void OnDestroy()
    {
        if(miniGame != null) 
            miniGame.OnThemeChosen -= ShowTheme;
    }

    //Note
    //Only works if the main stat is the 1st stat on scriptable object, etc.
    private void ShowTheme(ThemeData theme)
    {
        //Replace '_' with a ' ' (Space)
        //Dark_Romance = "Dark Romance"
        theme.theme.ToString().Replace('_', ' ');
        themeNameText.text = theme.theme.ToString();
        themeDescriptionText.text = theme.themeDescription;

        //1st Entry on Asset is main stat
        //2nd Entry on Asset is secondary
        mainStatText.text = FormatStat(theme, 0);
        secondaryStatText.text = FormatStat(theme, 1);
    }

    private string FormatStat(ThemeData theme, int index)
    {
        //Theme doesn't have a stat at this position
        if(index >= theme.StatEntries.Count) return "";

        StatEntry entry = theme.StatEntries[index];

        //Output in correct format
        return $"{entry.stat}: {entry.value:0.#}%";
    }
}
