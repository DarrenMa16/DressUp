
// using UnityEngine;
// using UnityEngine.SceneManagement;

// public class SceneManager1 : MonoBehaviour
// {
//     public float transitionTime = 1f;
//     public Animator transition;

//     public static SceneManager1 Instance { get; private set; }

//     void Awake()
//     {
//         if (Instance != null)
//         {
//             Destroy(gameObject);
//             return;
//         }

//         Instance = this;
//         DontDestroyOnLoad(gameObject);
//     }

//     public void LoadNextScene()
//     {
//         if (SceneManager.GetActiveScene().name == "3_DialoguePostLevel2")
//         {
//             SceneManager.LoadScene("3_TitleScreen");
//             return;
//         }

//         int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
//         SceneManager.LoadScene(nextIndex);
//     }

//     public void FreeDressMode()
//     {
//         SceneManager.LoadScene("3_FreePlay");
//     }

//     public void NarrativeMode()
//     {
//         SceneManager.LoadScene("3_Dressup_1");
//     }

//     void Start()
//     {
//     }

//     void Update()
//     {
//     }
// }

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager1 : MonoBehaviour
{
    public static SceneManager1 Instance { get; private set; }

    [Header("Scene Transition")]
    public Animator transition;
    public float transitionTime = 1f;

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
            StartCoroutine(PlayTransition("3_TitleScreen"));
            return;
        }

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        StartCoroutine(PlayTransition(nextIndex));
    }

    public void FreeDressMode()
    {
        StartCoroutine(PlayTransition("3_FreePlay"));
    }

    public void NarrativeMode()
    {
        StartCoroutine(PlayTransition("3_Dressup_1"));
    }

    IEnumerator PlayTransition(int sceneIndex)
    {
        transition.SetTrigger("Start");

        yield return new WaitForSeconds(transitionTime);

        SceneManager.LoadScene(sceneIndex);

        yield return null;

        transition.SetTrigger("End");
    }

    IEnumerator PlayTransition(string sceneName)
    {
        transition.SetTrigger("Start");

        yield return new WaitForSeconds(transitionTime);

        SceneManager.LoadScene(sceneName);

        yield return null;

        transition.SetTrigger("End");
    }
}
