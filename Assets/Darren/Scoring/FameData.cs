using System;
using System.Collections.Generic;
using UnityEngine;

public enum FameTier
{
    Unknown,
    AmateurStylist,
    EmergingStylist,
    RisingStylist,
    RecognizedStylist,
    InfluentialStylist,
    CelebrityStylist,
    EliteStylist,
    IconicStylist,
    FashionLegend
}

[CreateAssetMenu(fileName = "FameData", menuName = "Scriptable Objects/FameData")]
public class FameData : ScriptableObject
{
    [Header("Name & Description")]
    public FameTier fameTier;
    [TextArea(3, 6)]
    public string tierDescription;

    [Header("Tier Stats")]
    public int minimumFollowers;
    public float fameBonus;
}
