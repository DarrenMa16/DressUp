using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.ComponentModel;

public class ScorePanel : MonoBehaviour
{
    [Header("Source")]
    [SerializeField] private MiniGame miniGame;

    [Header("Model")]
    [SerializeField] private GameObject model;

    [Header("Score Panel")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private TMP_Text messageText;

    [Header("Vars")]
    private bool win = false;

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
        //Turn Off Model
        model.SetActive(false);

        //Debug.Log("ShowScore was called!");

        scoreText.text = "Score: " + score.finalScore.ToString("0");

        messageText.text = score.tier.message;

        if(score.tier != null) 
            rankText.text = "Rank: " + score.tier.tierName;
        else 
            rankText.text = "";

        gameObject.SetActive(true);
    }

    //Win or Lose
    public void Win(ScoreBreakdown score)
    {
        if(score.finalScore >= 60)
        {
            win = true;
        }
    }

    public void ClosePanel()
    {
        //Turn Off Panel
        gameObject.SetActive(false);

        //Turn On Model
        model.SetActive(true);
    }
}
