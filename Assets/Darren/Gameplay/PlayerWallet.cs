using UnityEngine;

public static class PlayerWallet
{
    public static float Budget { get; private set; }

    public static event System.Action<float> OnBudgetChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() { Budget = 0; }

    public static void Set(float amount)
    {
        Budget = amount;
        OnBudgetChanged?.Invoke(Budget);
    }

    public static bool TrySpend(float amount)
    {
        if(amount > Budget) return false;

        Budget -= amount;
        OnBudgetChanged?.Invoke(Budget);
        return true;
    }
}
