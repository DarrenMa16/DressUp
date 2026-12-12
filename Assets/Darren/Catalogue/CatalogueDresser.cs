using UnityEngine;
using System;
using System.IO.Pipes;

public class CatalogueDresser : MonoBehaviour
{
    [Serializable]
    public class Piece
    {
        public string pieceName;
        public GameObject defaultLook;
        public GameObject altLook;
    }

    public bool showingAlt = false;

    public void Select(int index)
    {
        if(index < 0 || index >= pieces.Length) return;

        if(index == currentPiece) { 
            HideAll(); 
            return; 
        }

        currentPiece = index;
        showingAlt = false;
        ShowCurrent();
    }
    
    public void ToggleColorWay()
    {
        if(currentPiece < 0) return;
        showingAlt = !showingAlt;
        ShowCurrent();
    }

    public void HideAll()
    {
        currentPiece = -1;
        showingAlt = false;

        for(int i = 0; i < pieces.Length; i++)
        {
            if(pieces[i].defaultLook != null)
                pieces[i].defaultLook.SetActive(false);
            
            if(pieces[i].altLook != null)
                pieces[i].altLook.SetActive(false);
        }
    }

    void ShowCurrent()
    {
        for(int i = 0; i < pieces.Length; i++)
        {
            bool isCurrent = (i == currentPiece);

            if(pieces[i].defaultLook != null)
                pieces[i].defaultLook.SetActive(isCurrent && !showingAlt);
            
            if(pieces[i].altLook != null)
                pieces[i].altLook.SetActive(isCurrent && showingAlt);
        }
    }
}
