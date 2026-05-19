using UnityEngine;

public class FishCapsule : MonoBehaviour
{
    [Header("Fish inside this capsule")]
    public GameObject fishPrefab;

    [Header("Shelf")]
    public ShelfManager shelfManager;

    public void SetShelfManager(ShelfManager manager)
    {
        shelfManager = manager;
    }
}