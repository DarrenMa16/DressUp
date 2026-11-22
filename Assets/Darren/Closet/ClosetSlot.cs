using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ClosetSlot : MonoBehaviour
{
    public Clothing item;
    public List<Clothing> Container = new List<Clothing>();
}
