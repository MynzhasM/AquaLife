using UnityEngine;
using TMPro;

public class AquariumManager : MonoBehaviour
{
    [Header("Aquarium Info")]
    public string aquariumName = "Aquarium 1";

    [Header("Capacity")]
    public int maxFish = 5;
    public int currentFish = 0;

    [Header("UI")]
    public TMP_Text capacityText;

    [Header("Fish Settings")]
    public Transform fishParent;
    public Transform[] swimPoints;

    [Header("Spawn")]
    public Transform fishSpawnPoint;

    void Start()
    {
        RefreshAquariumUI();
    }

    void Update()
    {
        RefreshAquariumUI();
    }

    public bool CanAddFish()
    {
        AquariumStats stats = GetStats();

        // Capacity counts alive + dead fish until dead fish disappears
        return stats.currentFish < maxFish;
    }

    public bool AddFish(GameObject fishPrefab)
    {
        if (!CanAddFish())
        {
            Debug.Log(aquariumName + " is full.");
            RefreshAquariumUI();
            return false;
        }

        if (fishPrefab == null)
        {
            Debug.LogError("Fish prefab is missing!");
            return false;
        }

        Vector3 spawnPosition = fishSpawnPoint != null ? fishSpawnPoint.position : transform.position;

        GameObject newFish = Instantiate(fishPrefab, spawnPosition, Quaternion.identity);

        if (fishParent != null)
        {
            newFish.transform.SetParent(fishParent);
        }

        FishSwim fishSwim = newFish.GetComponent<FishSwim>();
        if (fishSwim != null)
        {
            fishSwim.swimPoints = swimPoints;
        }

        FishSwim fishSwimChild = newFish.GetComponentInChildren<FishSwim>();
        if (fishSwimChild != null)
        {
            fishSwimChild.swimPoints = swimPoints;
        }

        RefreshAquariumUI();

        Debug.Log("Fish added to " + aquariumName);

        return true;
    }

    public void FeedAquarium(float hungerRestore, float healthRestore)
    {
        if (fishParent == null)
        {
            Debug.LogWarning(aquariumName + " fishParent is missing.");
            return;
        }

        FishIncome[] fishList = fishParent.GetComponentsInChildren<FishIncome>();

        if (fishList.Length == 0)
        {
            Debug.Log(aquariumName + " has no fish to feed.");
            return;
        }

        foreach (FishIncome fish in fishList)
        {
            fish.Feed(hungerRestore, healthRestore);
        }

        RefreshAquariumUI();

        Debug.Log(aquariumName + " was fed.");
    }

    public bool NeedsFood()
    {
        AquariumStats stats = GetStats();

        if (stats.aliveFish <= 0)
            return false;

        return stats.averageHunger <= 25 || stats.averageHealth <= 50;
    }

    public bool HasDeadFish()
    {
        AquariumStats stats = GetStats();
        return stats.deadFish > 0;
    }

    public void RefreshAquariumUI()
    {
        AquariumStats stats = GetStats();

        currentFish = stats.currentFish;

        if (capacityText != null)
        {
            capacityText.text =
                aquariumName +
                "\nAlive: " + stats.aliveFish + " / " + maxFish +
                "\nDead: " + stats.deadFish;
        }
    }

    public AquariumStats GetStats()
    {
        AquariumStats stats = new AquariumStats();

        stats.aquariumName = aquariumName;
        stats.maxFish = maxFish;

        if (fishParent == null)
        {
            stats.currentFish = 0;
            stats.aliveFish = 0;
            stats.deadFish = 0;
            stats.averageHunger = 0;
            stats.averageHealth = 0;
            stats.status = "NO DATA";
            return stats;
        }

        FishIncome[] fishList = fishParent.GetComponentsInChildren<FishIncome>();

        stats.currentFish = fishList.Length;

        if (fishList.Length == 0)
        {
            stats.aliveFish = 0;
            stats.deadFish = 0;
            stats.averageHunger = 0;
            stats.averageHealth = 0;
            stats.status = "EMPTY";
            return stats;
        }

        float totalHunger = 0f;
        float totalHealth = 0f;

        int aliveFish = 0;
        int deadFish = 0;

        foreach (FishIncome fish in fishList)
        {
            if (fish.isDead)
            {
                deadFish++;
                continue;
            }

            aliveFish++;
            totalHunger += fish.hunger;
            totalHealth += fish.health;
        }

        stats.aliveFish = aliveFish;
        stats.deadFish = deadFish;

        if (aliveFish == 0)
        {
            stats.averageHunger = 0;
            stats.averageHealth = 0;
            stats.status = "DEAD";
            return stats;
        }

        stats.averageHunger = Mathf.RoundToInt(totalHunger / aliveFish);
        stats.averageHealth = Mathf.RoundToInt(totalHealth / aliveFish);

        if (deadFish > 0)
        {
            stats.status = "WARNING";
        }
        else if (stats.averageHunger <= 25)
        {
            stats.status = "HUNGRY";
        }
        else if (stats.averageHealth <= 50)
        {
            stats.status = "LOW HEALTH";
        }
        else
        {
            stats.status = "STABLE";
        }

        return stats;
    }
}

public class AquariumStats
{
    public string aquariumName;

    public int currentFish;
    public int aliveFish;
    public int deadFish;
    public int maxFish;

    public int averageHunger;
    public int averageHealth;

    public string status;
}