using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class CatalogueUIManager : MonoBehaviour
{
    [Header("Main UI Panels")]
    [SerializeField] private GameObject tablePanel;
    [SerializeField] private GameObject cataloguePanel;
    [SerializeField] private GameObject phonePanel;
    [SerializeField] private GameObject model;
    [SerializeField] private GameObject catalogueButton;
    [SerializeField] private GameObject phoneButton;
    private Button phoneButtonComponent;
    private Button catalogueButtonComponent;
    private OnHover phoneHover;
    private OnHover catalogueHover;

    [Header("Catalogue UI Bar")]
    [SerializeField] private Button seidusant;
    [SerializeField] private Button bellaire;
    [SerializeField] private Button vespera;
    [SerializeField] private Button splain;
    [SerializeField] private Button moomoo;

    [Header("Catalogue UI Pages")]
    [SerializeField] private GameObject seidusantPage;
    [SerializeField] private GameObject bellairePage;
    [SerializeField] private GameObject vesperaPage;
    [SerializeField] private GameObject splainPage;
    [SerializeField] private GameObject moomooPage;

    void Start()
    {
        //Main UI Pages
        tablePanel.SetActive(true);
        cataloguePanel.SetActive(false);
        phonePanel.SetActive(false);

        //Catalogue UI Pages
        seidusantPage.SetActive(true);
        bellairePage.SetActive(false);
        vesperaPage.SetActive(false);
        splainPage.SetActive(false);
        moomooPage.SetActive(false);

        //Get Ref for Phone Button Components
        if(phoneButton != null)
        {
            phoneButtonComponent = phoneButton.GetComponent<Button>();
            phoneHover = phoneButton.GetComponent<OnHover>();
        }

        //Get Ref for Catalogue Button Components
        if(catalogueButton != null)
        {
            catalogueButtonComponent = catalogueButton.GetComponent<Button>();
            catalogueHover = catalogueButton.GetComponent<OnHover>();
        }
    }

    void Update()
    {
        bool canInteract = !DialogueManager.IsDialogueActive;

        if (phoneButtonComponent != null) phoneButtonComponent.interactable = canInteract;
        if (catalogueButtonComponent != null) catalogueButtonComponent.interactable = canInteract;

        if (phoneHover != null) phoneHover.enabled = canInteract;
        if (catalogueHover != null) catalogueHover.enabled = canInteract;
    }

    //Open & Close Catalogue / Phone Panels
    public void OpenCataloguePanel()
    {

        if (DialogueManager.IsDialogueActive)
        {
            return;
        }

        StartCoroutine(SwitchPanel(cataloguePanel, tablePanel));
    }
    public void CloseCataloguePanel()
    {
        StartCoroutine(SwitchPanel(tablePanel, cataloguePanel));
    }
    public void OpenPhonePanel()
    {
        
        if (DialogueManager.IsDialogueActive)
        {
            return;
        }

        StartCoroutine(SwitchPanel(phonePanel, tablePanel));
        //model.SetActive(false);
    }
    public void ClosePhonePanel()
    {
        StartCoroutine(SwitchPanel(tablePanel, phonePanel));
        //model.SetActive(true);
    }

    //Switch Catalogue Pages
    public void SwitchToSeidusantPage()
    {
        AllCataloguePagesOff();
        seidusantPage.SetActive(true);
    }
    public void SwitchToBellairePage()
    {
        AllCataloguePagesOff();
        bellairePage.SetActive(true);
    }
    public void SwitchToVesperaPage()
    {
        AllCataloguePagesOff();
        vesperaPage.SetActive(true);
    }
    public void SwitchToSplainPage()
    {
        AllCataloguePagesOff();
        splainPage.SetActive(true);
    }
    public void SwitchToMooMooPage()
    {
        AllCataloguePagesOff();
        moomooPage.SetActive(true);
    }

    //Open & Close Panel Helper
    private IEnumerator OpenPanel(GameObject panel)
    {
        panel.SetActive(true);
        yield return null;
    }
    private IEnumerator ClosePanel(GameObject panel)
    {
        panel.SetActive(false);
        yield return null;
    }
    
    //Switch Catalogue Pages Helper
    private void AllCataloguePagesOff()
    {
        seidusantPage.SetActive(false);
        bellairePage.SetActive(false);
        vesperaPage.SetActive(false);
        splainPage.SetActive(false);
        moomooPage.SetActive(false);
    }

    //Switch Panels
    private IEnumerator SwitchPanel(GameObject panelToOpen, GameObject panelToClose)
    {
        yield return StartCoroutine(ClosePanel(panelToClose));
        //yield return new WaitForSeconds(0.01f);
        yield return StartCoroutine(OpenPanel(panelToOpen));
    }

}
