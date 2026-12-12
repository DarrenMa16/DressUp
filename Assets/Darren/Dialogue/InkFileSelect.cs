using UnityEngine;
using Ink.UnityIntegration;

public class InkFileSelect : MonoBehaviour
{

    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private InkFile terribleInk;
    [SerializeField] private InkFile okayInk;
    [SerializeField] private InkFile goodInk;
    [SerializeField] private float terribleScore = 60f;
    [SerializeField] private float goodScore = 80f;
    [SerializeField] private bool useDebugScore = false;
    [SerializeField] private float debugScore = 70f;


    // Awake runs
    void Awake()
    {
        InkFile chosenFile = PickFile();
        dialogueManager.inkFile= chosenFile;

    }

        public InkFile PickFile()
        {
            
            float score = 0f;

            if (useDebugScore)
        {
            score = debugScore;
        } else
        {
           
            if(GameProgressSave.Instance == null)
            {
                return okayInk;
            }

            if(GameProgressSave.Instance.IsLevel1Played() == false)
            {
                return okayInk;
            }

            score = GameProgressSave.Instance.GetLevel1Score();


        }

        if(score < terribleScore)
        {
            return terribleInk;
        }
        else if(score < goodScore)
        {
            return okayInk;
        }
        else
        {
            return goodInk;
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
