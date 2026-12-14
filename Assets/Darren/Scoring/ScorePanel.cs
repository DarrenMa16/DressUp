using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ScorePanel : MonoBehaviour
{
    [Header("Source")]
    [SerializeField] private MiniGame miniGame;
    [SerializeField] private NarrativeGame narrativeGame;
    [SerializeField] private MoneyDisplay moneyDisplay;
    [SerializeField] private CharacterTurner characterTurner;

    [Header("All UI Elements for Dressup")]
    [SerializeField] private GameObject dressupContainer;

    [Header("Model")]
    [SerializeField] private GameObject model;

    //Saved OG World Placement
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;

    //Target World Placement
    private readonly Vector3 targetPosition = new Vector3(4.11f, 0.18f, 92.38f);
    private readonly Quaternion targetRotation = new Quaternion(0.0f, 0.9949331f, 0.0f, -0.1005397f);
    private readonly Vector3 targetScale = new Vector3(0.84f, 0.84f, 0.84f);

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
        
        if(model != null)
        {
            originalPosition = model.transform.position;
            originalRotation = model.transform.rotation;
            originalScale = model.transform.localScale;
            characterTurner = model.GetComponent<CharacterTurner>();
        }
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
        //Turn Off UI Canvas for Dressup
        if(dressupContainer != null) 
            dressupContainer.SetActive(false);

        //Move Model to Place
        MoveToTarget();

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
        //Narrative Mode
            //close panel + move to next scen e
        if(SceneManager.GetActiveScene().name.StartsWith("3_Dressup"))
        {
            if(SceneManagerScript.Instance != null){
               
                SceneManagerScript.Instance.LoadNextScene();

            }
        }
        else
        {
            //FREEPLAY ONLY STUFF
                //Turn Off Panel
            gameObject.SetActive(false);

            //Turn Back on Dress Up UI
            dressupContainer.SetActive(true);

            //Return Model to Original Position
            MoveBackToOriginal();

            //Turn on shopping cart
            moneyDisplay.cartObject.SetActive(true);
        }
    }

    //Helper Functions
    public void MoveToTarget()
    {
        if(model == null) return;

        model.transform.SetPositionAndRotation(targetPosition, targetRotation);
        model.transform.localScale = targetScale;

        if(characterTurner != null)
        {
            characterTurner.SetRotation(200.3f);
            characterTurner.canTurn = false;
        }
        else
        {
            model.transform.rotation = targetRotation;
        }
    }

    public void MoveBackToOriginal()
    {
        if(model == null) return;
        
        model.transform.SetPositionAndRotation(originalPosition, originalRotation);
        model.transform.localScale = originalScale;

        if(characterTurner != null)
        {
            characterTurner.SetRotation(originalRotation.eulerAngles.y);
            characterTurner.canTurn = true;
        }
        else
        {
            model.transform.rotation = originalRotation;
        }
    }
}
