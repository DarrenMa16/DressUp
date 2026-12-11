using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ThemePanel : MonoBehaviour
{
    [Header("Source")]
    [SerializeField] private MiniGame miniGame;
    [SerializeField] private NarrativeGame narrativeGame;
    [SerializeField] private AttributeIcons icons;

    [Header("Theme Panel")]
    [SerializeField] private TMP_Text themeNameText;
    [SerializeField] private TMP_Text mainStatText;
    [SerializeField] private Image mainStatImage;
    [SerializeField] private TMP_Text secondaryStatText;
    [SerializeField] private Image secondaryStatImage;
    [SerializeField] private TMP_Text themeDescriptionText;

    void Start()
    {
        if(miniGame != null)
        {
             //Listen for new themes being chosen in the MiniGame
            miniGame.OnThemeChosen += ShowTheme;

            //Theme may have been picked before we started so show it now
            if(miniGame.CurrentTheme != null) ShowTheme(miniGame.CurrentTheme);
        }

        if(narrativeGame != null)
        {
             //Listen for new themes being chosen in the MiniGame
            narrativeGame.OnThemeChosen += ShowTheme;

            //Theme may have been picked before we started so show it now
            if(narrativeGame.CurrentTheme != null) ShowTheme(narrativeGame.CurrentTheme);
        }
    }

    void OnDestroy()
    {
        if(miniGame != null) 
            miniGame.OnThemeChosen -= ShowTheme;
        
        if(narrativeGame != null)
            narrativeGame.OnThemeChosen -= ShowTheme;
    }

    //Note
    //Only works if the main stat is the 1st stat on scriptable object, etc.
    private void ShowTheme(ThemeData theme)
    {
        //Replace '_' with a ' ' (Space)
        //Dark_Romance = "Dark Romance"
        themeNameText.text = theme.theme.ToString().Replace('_', ' ');
        themeDescriptionText.text = theme.themeDescription;

        //Use ShowStat to output both icon & text
        ShowStat(theme, 0, mainStatImage, mainStatText);
        ShowStat(theme, 1, secondaryStatImage, secondaryStatText);
    }

    private void ShowStat(ThemeData theme, int position, Image icon, TMP_Text text)
    {
        //Theme has no stats at this posiiton -> hide the stats
        if(position >= theme.StatEntries.Count)
        {
            icon.gameObject.SetActive(false);
            text.gameObject.SetActive(false);
        }

        //First entry on the asset = main stat
        StatEntry entry = theme.StatEntries[position];

        icon.gameObject.SetActive(true);
        text.gameObject.SetActive(true);

        icon.sprite = icons.GetStatIcon(entry.stat);
        text.text = $"{entry.stat}";

        //Text with percentage
        //text.text = $"{entry.stat}: {entry.value:0.#}%";
    }
}
