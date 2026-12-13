using UnityEngine;
using System;

public enum MannequinType { Torso, Bot, Arm, Head, Shoes }

public class CatalogueDresser : MonoBehaviour
{
    [Serializable]
    public class Piece
    {
        public string pieceName;
        public MannequinType type;
        public GameObject defaultLook;
        public GameObject altLook;
    }

    [SerializeField] private Piece[] pieces;
    
    //one slot per type, -1 = nothing shown
    private int[] currentPiece;

    //one slot per type
    private bool[] showingAlt;

    void Awake()
    {
        int typeCount = Enum.GetValues(typeof(MannequinType)).Length;
        currentPiece = new int[typeCount];
        showingAlt = new bool[typeCount];

        HideAll();
    }

    //Buttons call this, dragging in the piece's default look object
    public void Select(GameObject piece)
    {
        int index = FindPiece(piece);
        if (index < 0) return;

        int t = (int)pieces[index].type;

        //Clicking the shown piece takes it off
        //Otherwise replace whatever was on this mannequin type
        if(currentPiece[t] == index)
        {
            //Already shown, so take off
            currentPiece[t] = -1;
        }
        else
        {
            //Show this piece instead
            currentPiece[t] = index;
        }


        showingAlt[t] = false;

        RefreshType(t);
    }

    //Flips the colourway on every mannequin that has a piece showing
    public void ToggleColorWay()
    {
        for (int t = 0; t < currentPiece.Length; t++)
            ToggleColorWay(t);
    }

    //Flips one type only (0 = Torso, 1 = Bot, 2 = Arm, 3 = Head)
    public void ToggleColorWay(int typeIndex)
    {
        if (typeIndex < 0 || typeIndex >= currentPiece.Length) return;
        if (currentPiece[typeIndex] < 0) return;

        showingAlt[typeIndex] = !showingAlt[typeIndex];
        RefreshType(typeIndex);
    }

    public void HideAll()
    {
        for (int t = 0; t < currentPiece.Length; t++)
        {
            currentPiece[t] = -1;
            showingAlt[t] = false;
            RefreshType(t);
        }
    }

    private int FindPiece(GameObject piece)
    {
        for (int i = 0; i < pieces.Length; i++)
        {
            if (pieces[i].defaultLook == piece) return i;
        }
        return -1;
    }

    //Only touches pieces of this type, so other mannequins stay as they are
    private void RefreshType(int t)
    {
        for (int i = 0; i < pieces.Length; i++)
        {
            if ((int)pieces[i].type != t) continue;

            bool isCurrent = (i == currentPiece[t]);

            if (pieces[i].defaultLook != null)
                pieces[i].defaultLook.SetActive(isCurrent && !showingAlt[t]);

            if (pieces[i].altLook != null)
                pieces[i].altLook.SetActive(isCurrent && showingAlt[t]);
        }
    }
}