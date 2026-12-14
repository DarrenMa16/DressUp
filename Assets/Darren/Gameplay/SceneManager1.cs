
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager1 : MonoBehaviour
{
    public float transitionTime = 1f;
    public Animator transition;

    public static SceneManager1 Instance { get; private set; }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadNextScene()
    {
        if (SceneManager.GetActiveScene().name == "3_DialoguePostLevel2")
        {
            SceneManager.LoadScene("3_TitleScreen");
            return;
        }

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextIndex);
    }

    public void FreeDressMode()
    {
        SceneManager.LoadScene("3_FreePlay");
    }

    public void NarrativeMode()
    {
        SceneManager.LoadScene("3_Dressup_1");
    }

    void Start()
    {
    }

    void Update()
    {
    }
}
