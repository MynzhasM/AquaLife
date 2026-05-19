using UnityEngine;

public class IncomeManager : MonoBehaviour
{
    [Header("References")]
    public AquaShopManager shopManager;

    [Header("Income Settings")]
    public float incomeInterval = 10f;

    private float timer = 0f;

    void Update()
    {
        // unscaledDeltaTime работает даже когда Time.timeScale = 0
        timer += Time.unscaledDeltaTime;

        if (timer >= incomeInterval)
        {
            timer = 0f;
            CollectIncome();
        }
    }

    void CollectIncome()
    {
        FishIncome[] allFish = FindObjectsOfType<FishIncome>();

        int totalIncome = 0;

        foreach (FishIncome fish in allFish)
        {
            totalIncome += fish.incomeAmount;
        }

        if (totalIncome > 0 && shopManager != null)
        {
            shopManager.AddMoney(totalIncome);
            Debug.Log("Income collected: $" + totalIncome);
        }
    }
}