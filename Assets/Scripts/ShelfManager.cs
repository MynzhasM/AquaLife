using UnityEngine;

public class ShelfManager : MonoBehaviour
{
    [Header("Shelf Slots")]
    public Transform[] slots;

    private GameObject[] placedCapsules;

    void Awake()
    {
        placedCapsules = new GameObject[slots.Length];
    }

    public bool HasFreeSlot()
    {
        for (int i = 0; i < placedCapsules.Length; i++)
        {
            if (placedCapsules[i] == null)
            {
                return true;
            }
        }

        return false;
    }

    public bool PlaceCapsule(GameObject capsulePrefab)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (placedCapsules[i] == null)
            {
                GameObject capsule = Instantiate(
                    capsulePrefab,
                    slots[i].position,
                    slots[i].rotation
                );

                capsule.transform.SetParent(slots[i]);
                capsule.transform.localPosition = Vector3.zero;
                capsule.transform.localRotation = Quaternion.identity;

                placedCapsules[i] = capsule;

                FishCapsule fishCapsule = capsule.GetComponent<FishCapsule>();
                if (fishCapsule != null)
                {
                    fishCapsule.SetShelfManager(this);
                }

                return true;
            }
        }

        Debug.Log("Shelf is full!");
        return false;
    }

    public bool ReturnExistingCapsule(GameObject capsule)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (placedCapsules[i] == null)
            {
                capsule.transform.SetParent(slots[i]);
                capsule.transform.position = slots[i].position;
                capsule.transform.rotation = slots[i].rotation;
                capsule.transform.localPosition = Vector3.zero;
                capsule.transform.localRotation = Quaternion.identity;

                Collider col = capsule.GetComponent<Collider>();
                if (col != null)
                {
                    col.enabled = true;
                }

                Rigidbody rb = capsule.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                }

                placedCapsules[i] = capsule;

                FishCapsule fishCapsule = capsule.GetComponent<FishCapsule>();
                if (fishCapsule != null)
                {
                    fishCapsule.SetShelfManager(this);
                }

                Debug.Log("Capsule returned to shelf slot: " + (i + 1));
                return true;
            }
        }

        Debug.Log("Shelf is full!");
        return false;
    }

    public void FreeSlot(GameObject capsule)
    {
        for (int i = 0; i < placedCapsules.Length; i++)
        {
            if (placedCapsules[i] == capsule)
            {
                placedCapsules[i] = null;
                return;
            }
        }
    }
}