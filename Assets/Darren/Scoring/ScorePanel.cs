using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.ComponentModel;

public class ScorePanel : MonoBehaviour
{
    [Header("Source")]
    [SerializeField] private MiniGame miniGame;
    [SerializeField] private NarrativeGame narrativeGame;
    [SerializeField] private MoneyDisplay moneyDisplay;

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
        if(miniGame != null)
            miniGame.OnOutfitScored += ShowScore;
        
        if(narrativeGame != null)
            narrativeGame.OnOutfitScored += ShowScore;
    }

    void Start()
    {
        gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if(miniGame != null)
            miniGame.OnOutfitScored -= ShowScore;
        
        if(narrativeGame != null)
            narrativeGame.OnOutfitScored -= ShowScore;
    }

    //MiniGame or NarrativeGame will call this function when Invoke is called
    public void ShowScore(ScoreBreakdown score)
    {
        
        Debug.Log("ShowScore was called");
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


        // close panel + move to next scene

        if(SceneManager.GetActiveScene().name.StartsWith("3_Dressup"))
        {
            if(SceneManagerScript.Instance != null){
               
                SceneManagerScript.Instance.LoadNextScene();

            }
        }

    //FREEPLAY ONLY STUFF
        //Turn Off Panel
        gameObject.SetActive(false);

        //Turn On Model
        model.SetActive(true);

        //Turn on shopping cart
        moneyDisplay.cartObject.SetActive(true);
    }
}
