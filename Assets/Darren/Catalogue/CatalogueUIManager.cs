using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class CatalogueUIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject tablePanel;
    [SerializeField] private GameObject cataloguePanel;
    [SerializeField] private GameObject phonePanel;
    
    [SerializeField] private Button catalogueCloseButton;
    [SerializeField] private Button phoneCloseButton;

    void Start()
    {
        tablePanel.SetActive(true);
        cataloguePanel.SetActive(false);
        phonePanel.SetActive(false);
    }

    //Open & Close Catalogue / Phone Panels
    public void OpenCataloguePanel()
    {
        StartCoroutine(SwitchPanel(cataloguePanel, tablePanel));
    }
    public void CloseCataloguePanel()
    {
        StartCoroutine(SwitchPanel(tablePanel, cataloguePanel));
    }
    public void OpenPhonePanel()
    {
        StartCoroutine(SwitchPanel(phonePanel, tablePanel));
    }
    public void ClosePhonePanel()
    {
        StartCoroutine(SwitchPanel(tablePanel, phonePanel));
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

    //Switch Panels
    private IEnumerator SwitchPanel(GameObject panelToOpen, GameObject panelToClose)
    {
        yield return StartCoroutine(ClosePanel(panelToClose));
        yield return new WaitForSeconds(0.1f);
        yield return StartCoroutine(OpenPanel(panelToOpen));
    }

}
