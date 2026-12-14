using UnityEngine;
using System.Collections.Generic;

public class CharacterDresser : MonoBehaviour
{
    [SerializeField] private Transform clothesRoot;
    [SerializeField] private GameObject bra;
    [SerializeField] private GameObject panties;
    [SerializeField] private GameObject heelsModel;
    [SerializeField] private GameObject flatsModel;
    [SerializeField] private GameObject nailsModel;

    void Start()
    {
        //Hide all clothing models at the start
        foreach (Transform child in clothesRoot)
        {
            child.gameObject.SetActive(false);
        }

        //Turn on default foot model
        heelsModel.SetActive(true);
        flatsModel.SetActive(false);

        //Turn on bra & panties
        bra.SetActive(true);
        panties.SetActive(true);

        //Listen for equip / unequip events from the ClosetManager
        ClosetManager.Instance.OnItemEquipped += Show;
        ClosetManager.Instance.OnItemUnequipped += Hide;
    }

    private void Show(Clothing item)
    {
        //Check which clothing type is being put on
        if(item.clothingType == ClothingType.Tops)
        {
            bra.SetActive(false);
        }

        if(item.clothingType == ClothingType.Bottoms)
        {
            panties.SetActive(false);
        }

        if(item.clothingType == ClothingType.Shoes)
        {
            if(item.feetType == FeetType.Heel)
            {
                flatsModel.SetActive(false);
                heelsModel.SetActive(true);
            }
            else if(item.feetType == FeetType.Flat)
            {
                flatsModel.SetActive(true);
                heelsModel.SetActive(false);
            }
        }

        if(item.clothingType == ClothingType.Dress)
        {
            bra.SetActive(false);
            panties.SetActive(false);
        }

        //Turn off nails
        if(item.itemName == "Necklace & Gloves (Blue)" || item.itemName == "Necklace & Gloves (White)")
        {
            nailsModel.SetActive(false);
        }

        SetVisible(item, true);
    }

    private void Hide(Clothing item)
    {
        if(item.clothingType == ClothingType.Tops)
        {
            bra.SetActive(true);
        }

        if(item.clothingType == ClothingType.Bottoms)
        {
            panties.SetActive(true);
        }

        if(item.clothingType == ClothingType.Dress)
        {
            bra.SetActive(true);
            panties.SetActive(true);
        }

        //Turn on nails
        if(item.itemName == "Necklace & Gloves")
        {
            nailsModel.SetActive(true);
        }
        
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