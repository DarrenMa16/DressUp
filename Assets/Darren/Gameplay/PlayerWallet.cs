using UnityEngine;

public static class PlayerWallet
{
    public static float Budget { get; private set; }
    public static float MaxBudget { get; private set; }

    public static event System.Action<float> OnBudgetChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() { 
        Budget = 0; 
        MaxBudget = 0;
    }

    //Set Starting Budget & Remembers it as the Max Budget
    public static void SetStartingBudget(float amount)
    {
        MaxBudget = amount;
        Budget = amount;
        OnBudgetChanged?.Invoke(Budget);
    }

    public static void Set(float amount)
    {
        Budget = amount;
        OnBudgetChanged?.Invoke(Budget);
    }
    
    //Reset Budget
    public static void ResetBudget()
    {
        Budget = MaxBudget;
        OnBudgetChanged?.Invoke(Budget);
    }

    public static bool TrySpend(float amount)
    {
        if(amount > Budget) return false;

        Budget -= amount;
        OnBudgetChanged?.Invoke(Budget);
        return true;
    }

    public static void SetRandomBudget(float min, float max, float step = 1000f)
    {
        float roll = UnityEngine.Random.Range(min, max);
        float rounded = Mathf.Round(roll / step) * step;
        rounded = Mathf.Clamp(rounded, min, max);

        SetStartingBudget(rounded);
    }
}
