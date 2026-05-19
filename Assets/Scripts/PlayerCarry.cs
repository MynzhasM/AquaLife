using UnityEngine;
using TMPro;

public class PlayerCarry : MonoBehaviour
{
    [Header("Camera")]
    public Camera playerCamera;

    [Header("Hold Point")]
    public Transform holdPoint;

    [Header("Settings")]
    public float interactDistance = 5f;

    [Header("UI Hint")]
    public TMP_Text hintText;

    private FishCapsule heldCapsule;
    private FoodPack heldFood;

    void Update()
    {
        UpdateHint();

        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }

        if (heldCapsule != null)
        {
            heldCapsule.transform.position = holdPoint.position;
            heldCapsule.transform.rotation = holdPoint.rotation;
        }

        if (heldFood != null)
        {
            heldFood.transform.position = holdPoint.position;
            heldFood.transform.rotation = holdPoint.rotation;
        }
    }

    void TryInteract()
    {
        if (heldCapsule == null && heldFood == null)
        {
            TryPickUpItem();
        }
        else if (heldCapsule != null)
        {
            TryPlaceOrReturnCapsule();
        }
        else if (heldFood != null)
        {
            TryFeedAquarium();
        }
    }

    void TryPickUpItem()
    {
        FishCapsule capsule = FindObjectInRay<FishCapsule>();

        if (capsule != null)
        {
            PickUpCapsule(capsule);
            return;
        }

        FoodPack food = FindObjectInRay<FoodPack>();

        if (food != null)
        {
            PickUpFood(food);
            return;
        }
    }

    public bool PickUpFoodFromShop(GameObject foodPrefab)
    {
        if (heldCapsule != null || heldFood != null)
        {
            ShowHint("Your hands are full.");
            return false;
        }

        if (foodPrefab == null)
        {
            Debug.LogError("Food prefab is missing.");
            return false;
        }

        GameObject foodObject = Instantiate(foodPrefab, holdPoint.position, holdPoint.rotation);

        FoodPack food = foodObject.GetComponent<FoodPack>();

        if (food == null)
        {
            Debug.LogError("Food prefab does not have FoodPack script.");
            Destroy(foodObject);
            return false;
        }

        PickUpFood(food);
        return true;
    }

    void PickUpFood(FoodPack food)
    {
        heldFood = food;

        Rigidbody rb = heldFood.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }

        Collider col = heldFood.GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = false;
        }

        heldFood.transform.SetParent(holdPoint);
        heldFood.transform.localPosition = Vector3.zero;
        heldFood.transform.localRotation = Quaternion.identity;


        Debug.Log("Picked up fish food.");
    }

    void PickUpCapsule(FishCapsule capsule)
    {
        heldCapsule = capsule;

        if (heldCapsule.shelfManager != null)
        {
            heldCapsule.shelfManager.FreeSlot(heldCapsule.gameObject);
        }

        Rigidbody rb = heldCapsule.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }

        Collider col = heldCapsule.GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = false;
        }

        heldCapsule.transform.SetParent(holdPoint);
        heldCapsule.transform.localPosition = Vector3.zero;
        heldCapsule.transform.localRotation = Quaternion.identity;


        Debug.Log("Picked up fish capsule.");
    }

    void TryFeedAquarium()
    {
        AquariumManager aquarium = FindObjectInRay<AquariumManager>();

        if (aquarium == null)
        {
            ShowHint("Carry food to an aquarium.");
            return;
        }

        aquarium.FeedAquarium(heldFood.hungerRestore, heldFood.healthRestore);

        Destroy(heldFood.gameObject);
        heldFood = null;


        Debug.Log("Aquarium fed.");
    }

    void TryPlaceOrReturnCapsule()
    {
        AquariumManager aquarium = FindObjectInRay<AquariumManager>();

        if (aquarium != null)
        {
            bool added = aquarium.AddFish(heldCapsule.fishPrefab);

            if (added)
            {
                Destroy(heldCapsule.gameObject);
                heldCapsule = null;


                Debug.Log("Fish placed in aquarium.");
            }

            return;
        }

        ShelfManager shelf = FindObjectInRay<ShelfManager>();

        if (shelf != null)
        {
            bool returned = shelf.ReturnExistingCapsule(heldCapsule.gameObject);

            if (returned)
            {
                heldCapsule = null;
                Debug.Log("Capsule returned to shelf.");
            }

            return;
        }

        ShowHint("Look at aquarium or shelf.");
    }

    void UpdateHint()
    {
        if (hintText == null)
            return;

        hintText.text = "";
        hintText.gameObject.SetActive(true);

        if (heldCapsule == null && heldFood == null)
        {
            FishCapsule capsule = FindObjectInRay<FishCapsule>();

            if (capsule != null)
            {
                ShowHint("[E] Pick up fish capsule");
                return;
            }

            FoodPack food = FindObjectInRay<FoodPack>();

            if (food != null)
            {
                ShowHint("[E] Pick up fish food");
                return;
            }

            return;
        }

        if (heldCapsule != null)
        {
            AquariumManager aquarium = FindObjectInRay<AquariumManager>();

            if (aquarium != null)
            {
                if (aquarium.CanAddFish())
                {
                    ShowHint("[E] Place fish in aquarium");
                }
                else
                {
                    ShowHint("Aquarium is full");
                }

                return;
            }

            ShelfManager shelf = FindObjectInRay<ShelfManager>();

            if (shelf != null)
            {
                ShowHint("[E] Return capsule to shelf");
                return;
            }

            ShowHint("Carry capsule to aquarium or shelf");
            return;
        }

        if (heldFood != null)
        {
            AquariumManager aquarium = FindObjectInRay<AquariumManager>();

            if (aquarium != null)
            {
                ShowHint("[E] Feed this aquarium");
                return;
            }

            ShowHint("Carry food to a hungry aquarium");
        }
    }

    T FindObjectInRay<T>() where T : Component
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit[] hits = Physics.RaycastAll(ray, interactDistance);

        T nearestObject = null;
        float nearestDistance = Mathf.Infinity;

        foreach (RaycastHit hit in hits)
        {
            T target = hit.collider.GetComponentInParent<T>();

            if (target != null && hit.distance < nearestDistance)
            {
                nearestObject = target;
                nearestDistance = hit.distance;
            }
        }

        return nearestObject;
    }

    void ShowHint(string message)
    {
        if (hintText == null)
            return;

        hintText.text = message;
        hintText.gameObject.SetActive(true);
    }
}