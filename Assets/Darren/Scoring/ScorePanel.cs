using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScorePanel : MonoBehaviour
{
    [Header("Source")]
    [SerializeField] private MiniGame miniGame;

    [Header("Score Panel")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text rankText;

    void Awake()
    {
        miniGame.OnOutfitScored += ShowScore;
    }

    void Start()
    {
        gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if(miniGame != null)
            miniGame.OnOutfitScored -= ShowScore;
    }

    //MiniGame will call this function when Invoke is called
    public void ShowScore(ScoreBreakdown score)
    {
        //Debug.Log("ShowScore was called!");

        scoreText.text = "Score: " + score.finalScore.ToString("0");

        if(score.tier != null) 
            rankText.text = "Rank: " + score.tier.tierName;
        else 
            rankText.text = "";

        gameObject.SetActive(true);
    }

    public void ClosePanel()
    {
        gameObject.SetActive(false);
    }
}
