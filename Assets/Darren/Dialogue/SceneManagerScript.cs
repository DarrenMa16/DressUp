
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScript : MonoBehaviour
{
    public static SceneManagerScript Instance { get; private set; }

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
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        StartCoroutine(PlayTransition(nextIndex));
    }

    public void LoadFreeplayScene()
    {
        StartCoroutine(PlayTransition("3_FreePlay"));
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
