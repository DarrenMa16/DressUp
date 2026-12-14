using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Ink.Runtime;
using Ink.UnityIntegration;
using TMPro;
using Unity.VisualScripting;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }
    // for phone calls tuff, so players can't interact with catalogue while on call
    public static bool IsDialogueActive {get; private set;}


    Story story;
    TextArchitect architect;
    
    [Header("Ink File")]
    //public TextAsset inkFile;
    public InkFile inkFile;

    [Header("Choice UI")]
    public Transform choicePanel;
    public GameObject choiceButtonPrefab;

    public CanvasGroup dialogueRoot;

    [Header("Ink Variables")]
    public string char_choice;

    [Header("Catalogue")]
    public CatalogueUnlocker catalogueUnlocker;

    [Header("Audio")]
    public AudioSource typeSource;
    public AudioClip type;

    Action onPhoneCallFinished;
    public int maxCallAttempts = 3;
    public int currentCallAttempts = 0;

    // scene switching bullpoop
    [Header("Scene Management")]
    public bool nextSceneIntro;
    public bool nextSceneCatalogue;
    public string[] catalogueAccessVariables;

    void Awake()
    {
        Instance = this;
    }

    public void LoadInky(InkFile newFile, Action callFinished = null)
    {

        onPhoneCallFinished = callFinished;

        inkFile = newFile;
        story = new Story(inkFile.storyJson);

        if(catalogueUnlocker != null) catalogueUnlocker.Bind(story);

        choicePanel.gameObject.SetActive(false);
        dialogueRoot.gameObject.SetActive(true);
        IsDialogueActive = true;

        ShowFirstLine();
        
    }

    void Start()
    {
        Debug.Log("inkFile: " + inkFile);
        Debug.Log("DialogueSystem.instance: " + DialogueSystem.instance);

        if (DialogueSystem.instance != null)
        {
            Debug.Log("dialogueContainer: " + DialogueSystem.instance.dialogueContainer);

            if (DialogueSystem.instance.dialogueContainer != null)
            {
                Debug.Log("dialogueText: " + DialogueSystem.instance.dialogueContainer.dialogueText);
            }
        }

        //Load Inky
        story = new Story(inkFile.storyJson);

        //Bind Catalogue Unlocker to Ink Story
        if(catalogueUnlocker != null) catalogueUnlocker.Bind(story);

        // Connect Architect to your DialogueSystem text
        architect = new TextArchitect(DialogueSystem.instance.dialogueContainer.dialogueText);

        //SceneManagerScript sm = SceneManagerScript.Instance;
        //Debug.Log("Current Scene: " + SceneManager.GetActiveScene().name);

        //Automatically go to first line
        ShowFirstLine();
        IsDialogueActive = true;

        //Declare Vars
        char_choice = (string) story.variablesState["char_choice"];

        //Sound
        if(typeSource != null && type != null)
        {
            typeSource.clip = type;
            typeSource.loop = true;
        }
    }

    void Update()
    {

        // when dialogue is hidden
        if (!IsDialogueActive)
        {
            return;
        }

        if(Input.GetKeyDown(KeyCode.Space))
        {
            //If text is still typing
            if(architect.isBuilding)
            {
                if(!architect.hurryUp)
                {
                    architect.hurryUp = true;
                }
                else
                {
                    architect.ForceComplete();

                    if (typeSource.isPlaying)
                    {
                        typeSource.Stop();
                    }
                }

                return;
            }

            AdvanceStory();
        }
    }

    public void AdvanceStory()
    {
        // If Ink has more text
        if (story.canContinue)
        {
            string line = story.Continue();

            ApplyTags();
            architect.Build(line);
            return;
        }

        // If no more text but there are choices
        if (story.currentChoices.Count > 0)
        {
            ShowChoices();
            return;
        }

        if(onPhoneCallFinished != null)
        {
            onPhoneCallFinished();
            onPhoneCallFinished = null;
        }

        Debug.Log("END OF STORY " + SceneManager.GetActiveScene().name);

        if (nextSceneIntro)
        {

            IsDialogueActive = false;
            SceneManager1.Instance.LoadNextScene();
            return;

        }

        if (nextSceneCatalogue)
        {
            // checking if any of the catalogues have been turned on
            foreach(string var in catalogueAccessVariables)
            {
                if (story.variablesState.GlobalVariableExistsWithName(var))
                {
                    if(Convert.ToInt32(story.variablesState[var]) == 1)
                    {
                        
                        IsDialogueActive = false;
                        SceneManager1.Instance.LoadNextScene();
                        return;

                    }
                }
            }

            if(nextSceneCatalogue && currentCallAttempts >= maxCallAttempts)
            {
                IsDialogueActive = false;
                SceneManager1.Instance.LoadNextScene();
                return;
            }


        }

        // new for phone scene, come back here if it screws things up
        EndDialogue();
        //SceneManagerScript sm = SceneManagerScript.Instance;
        //Debug.Log("Calling Scene Manager should be done?");
        //sm.SwitchSceneTime(SceneManager.GetActiveScene().name);
    }

    // Ends dialogue when text runs out
    void EndDialogue()
    {
        IsDialogueActive = false;
       
        choicePanel.gameObject.SetActive(false);
        dialogueRoot.gameObject.SetActive(false);

    }

    // to start dialogue manager again when phone call buttons
    // This might cause issues when stringing dialogue sequences, so
    // I'm flagging it for now
    public void startDialogue()
    {

        IsDialogueActive = true;
        dialogueRoot.gameObject.SetActive(true);
        
        AdvanceStory();

    }


    void ShowFirstLine()
    {
        if(story.canContinue)
        {
            string line = story.Continue();
            ApplyTags();
            architect.Build(line);
        }
    }

    //Allows user to use tags for characters, expressions, etc on Inky
    void ApplyTags()
    {
        foreach (string tag in story.currentTags)
        {
            string[] split = tag.Split(' ');

            if (split.Length < 2)
                continue;

            string prefix = split[0].ToLower();
            string param = string.Join(" ", split, 1, split.Length - 1);
            // string.Join(string separator, string[] array, int startIndex, int count)
            // join the words together when there is a space, then start taking elements from index 1 until the last element (which is split.Length - 1)

            switch (prefix)
            {
                case "speaker":
                    SetSpeaker(param);
                    break;

                case "expression":
                    SetExpression(param);
                    break;
                
                case "bg":
                    BackgroundController.Instance.SetBackground(param);
                    break;

                case "anim":
                    if(activeCharacter != null)
                        activeCharacter.PlayAnimation(param);
                    break;
                
                //Add more tags here
            }
        }
    }

    // ---- Character ----
    Character activeCharacter;

    void SetSpeaker(string speakerName)
    {
        activeCharacter = CharacterManager.Instance.GetCharacter(speakerName);

        if (activeCharacter != null)
        {
            DialogueSystem.instance.dialogueContainer.nameText.text = activeCharacter.characterName;

            //New Part: Activate the game object of the current speaker
            CharacterManager.Instance.SetActiveSpeaker(activeCharacter);
        }
        else
        {
            Debug.LogWarning("No character found: " + speakerName);
        }
    }

    //Set Expression Function
    void SetExpression(string expression)
    {
        if (activeCharacter != null)
            activeCharacter.SetExpression(expression);
    }

    // ---- Choices ---- //
    void ShowChoices()
    {
        choicePanel.gameObject.SetActive(true);

        // Deactivate the Textboxes
        dialogueRoot.gameObject.SetActive(false);

        // Clear old buttons
        foreach (Transform child in choicePanel)
            Destroy(child.gameObject);

        // Troubleshooting this section
        // Create a button for each choice
        for (int i = 0; i < story.currentChoices.Count; i++)
        {
            Choice c = story.currentChoices[i];
            GameObject buttonObj = Instantiate(choiceButtonPrefab, choicePanel);
            ChoiceButton btn = buttonObj.GetComponent<ChoiceButton>();
            btn.Init(c.text, i, OnChoiceSelected); //spawn button
        }
    }

    void OnChoiceSelected(int choiceIndex)
    {
        choicePanel.gameObject.SetActive(false);
        dialogueRoot.gameObject.SetActive(true);

        story.ChooseChoiceIndex(choiceIndex);

        AdvanceStory();
    }
}
