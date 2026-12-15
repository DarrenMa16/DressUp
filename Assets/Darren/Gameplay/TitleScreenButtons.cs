using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenButtons : MonoBehaviour
{

    public void OnNarrativePressed()
    {
        if(GameProgressSave.Instance != null)
        {
            GameProgressSave.Instance.ResetScores();
        }

        SceneManager.LoadScene("3_Dialogue");

    }

    public void OnFreePlayPressed()
    {
        SceneManager.LoadScene("3_FreePlay");
    }

    public void OnNoBudgetPlayPressed()
    {
        SceneManager.LoadScene("3_FreeDress_NoBudget");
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
