using UnityEngine;

public class AquariumPurchaseManager : MonoBehaviour
{
    [Header("Aquariums")]
    public GameObject[] aquariums;

    [Header("Settings")]
    public int startingUnlockedAquariums = 1;

    private int unlockedCount;

    void Start()
    {
        unlockedCount = startingUnlockedAquariums;

        for (int i = 0; i < aquariums.Length; i++)
        {
            aquariums[i].SetActive(i < unlockedCount);
        }
    }

    public bool CanBuyAquarium()
    {
        return unlockedCount < aquariums.Length;
    }

    public bool BuyNextAquarium()
    {
        if (!CanBuyAquarium())
        {
            Debug.Log("All aquariums already purchased!");
            return false;
        }

        aquariums[unlockedCount].SetActive(true);
        unlockedCount++;

        Debug.Log("New aquarium purchased! Total aquariums: " + unlockedCount);
        return true;
    }
}