using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [SerializeField] private float startingBudget = 50000f;

    private static bool initialized;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetFlag()
    {
        initialized = false;
    }

    void Awake()
    {
        if (initialized) return;
        initialized = true;

        PlayerWallet.Set(startingBudget);

        PlayerWallet.SetStartingBudget(startingBudget);
    }
}
