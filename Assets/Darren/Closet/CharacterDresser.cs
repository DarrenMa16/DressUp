using UnityEngine;
using System.Collections.Generic;

public class CharacterDresser : MonoBehaviour
{
    [SerializeField] private Transform clothesRoot;

    void Start()
    {
        //Hide all clothing models at the start
        foreach (Transform child in clothesRoot)
        {
            child.gameObject.SetActive(false);
        }

        //Listen for equip / unequip events from the ClosetManager
        ClosetManager.Instance.OnItemEquipped += Show;
        ClosetManager.Instance.OnItemUnequipped += Hide;
    }

    private void Show(Clothing item)
    {
        SetVisible(item, true);
    }

    private void Hide(Clothing item)
    {
        SetVisible(item, false);
    }

    private void SetVisible(Clothing item, bool visible)
    {
        Transform model = clothesRoot.Find(item.name);

        if(model != null)
        {
            model.gameObject.SetActive(visible);
        }
        else
        {
            //Debug.LogWarning($"No model found for {item.name} in {clothesRoot.name}");
        }
    }
}