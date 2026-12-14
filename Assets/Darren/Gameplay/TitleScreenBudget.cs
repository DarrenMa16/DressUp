using UnityEngine;

public class TitleScreenBudget : MonoBehaviour
{
    [SerializeField] private float narrativeStartingBudget = 50000f;

    void Start()
    {
        PlayerWallet.SetStartingBudget(narrativeStartingBudget);
    }
}