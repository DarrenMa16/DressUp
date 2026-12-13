using UnityEngine;
using UnityEngine.UI;
using Ink.UnityIntegration;

public class PhoneCallScript : MonoBehaviour
{

    public InkFile inkFileToPlay;
    public InkFile alreadyCalledFile;
    public CatalogueUIManager uiManager;

    bool alreadyCalled = false;

    void Awake()
    {
        alreadyCalled = false;
        CatalogueUnlocker.LockAllHouses();
    }

    public void pressed(){

        if(DialogueManager.IsDialogueActive)
        {
            return;
        }

        uiManager.ClosePhonePanel();

        if(!alreadyCalled){

            alreadyCalled = true;
            DialogueManager.Instance.currentCallAttempts += 1;
            DialogueManager.Instance.LoadInky(inkFileToPlay, uiManager.OpenPhonePanel);

        } else
        {

            DialogueManager.Instance.LoadInky(alreadyCalledFile, uiManager.OpenPhonePanel);
        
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
