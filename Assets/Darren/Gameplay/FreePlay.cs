using System.Collections.Generic;
using UnityEngine;

public class FreePlay : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] public ClosetManager closetManager;
    [SerializeField] public SoundManager soundManager;
    [SerializeField] private List<ThemeData> themes = new List<ThemeData>();
    [SerializeField] private ScoreTierData tierData;

    
    //Update Closet Manager to unlock all the clothes
    void Start()
    {
        CatalogueUnlocker.UnlockAllHouses();
    }

    void Update()
    {
        
    }

}
