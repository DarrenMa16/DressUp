using UnityEngine;

public class GameProgressSave : MonoBehaviour
{

    public static GameProgressSave Instance {get; private set;}

    public float badScore = 60f;
    public float goodScore = 80f;

// -1 means not played yet
    private float level1Score = -1f;
    private float level2Score = -1f;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


    public void SetLevel1Score(float score)
    {
        level1Score = score;
    }

    public float GetLevel1Score()
    {
        return level1Score;
    }

    public bool IsLevel1Played()
    {
        if(level1Score >= 0f)
        {
            return true;
        } else
        {
            return false;
        }
    }

    // level 2

     public void SetLevel2Score(float score)
    {
        level2Score = score;
    }

    public float GetLevel2Score()
    {
        return level2Score;
    }

    public bool IsLevel2Played()
    {
        if(level2Score >= 0f)
        {
            return true;
        } else
        {
            return false;
        }
    }

    public float GetTotalScore()
    {
        float total = 0f;

        if (IsLevel1Played())
        {
            total += level1Score;
        }
        if (IsLevel2Played())
        {
            total += level2Score;
        }
        return total;

    }

    public void ResetScores()
    {
        level1Score = -1f;
        level2Score = -1f;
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
