using UnityEngine;
using Ink.UnityIntegration;

public class FinalInkSelect : MonoBehaviour
{

    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private InkFile goodEndingInk;
    [SerializeField] private InkFile badEndingInk;

    private float goodEndingMinScore = 140f;

    void Awake()
    {
        InkFile chosenFile = PickFile();
        dialogueManager.inkFile = chosenFile;
    }

    public InkFile PickFile()
    {
        float total = 0f;

        if(GameProgressSave.Instance == null)
        {
            return badEndingInk;
        }

        total = GameProgressSave.Instance.GetTotalScore();
        
        if(total >= goodEndingMinScore)
        {
            PlayerWallet.ResetBudget();
            return goodEndingInk;
        }
        else
        {
            PlayerWallet.ResetBudget();
            return badEndingInk;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
