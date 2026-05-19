using UnityEngine;
using TMPro;

public class AquaShopManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject shopCanvas;
    public TMP_Text balanceText;
    public TMP_Text messageText;

    [Header("Money")]
    public int money = 100;

    [Header("Shelf")]
    public ShelfManager shelfManager;

    [Header("Fish Products")]
    public GameObject[] fishCapsulePrefabs;
    public string[] fishNames;
    public int[] fishPrices;

    [Header("Aquarium Purchase")]
    public AquariumPurchaseManager aquariumPurchaseManager;
    public int aquariumPrice = 100;

    [Header("Food")]
    public GameObject foodPackPrefab;
    public int foodPrice = 10;
    public PlayerCarry playerCarry;

    void Start()
    {
        CloseShop();
        UpdateBalanceText();
        SetMessage("Choose a fish capsule.");
    }

    void Update()
    {
        if (shopCanvas != null && shopCanvas.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseShop();
        }
    }

    public void OpenShop()
    {
        shopCanvas.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;

        UpdateBalanceText();
        SetMessage("Choose a product.");
    }

    public void CloseShop()
    {
        shopCanvas.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Time.timeScale = 1f;
    }

    public void BuyFish(int fishIndex)
    {
        if (fishIndex < 0 || fishIndex >= fishCapsulePrefabs.Length)
        {
            SetMessage("Fish product not found.");
            return;
        }

        if (fishIndex >= fishNames.Length || fishIndex >= fishPrices.Length)
        {
            SetMessage("Fish product data is missing.");
            return;
        }

        int price = fishPrices[fishIndex];

        if (money < price)
        {
            SetMessage("Not enough AquaCredits.");
            return;
        }

        if (shelfManager == null)
        {
            SetMessage("Shelf system is missing.");
            return;
        }

        if (!shelfManager.HasFreeSlot())
        {
            SetMessage("Shelf is full. Move a capsule first.");
            return;
        }

        bool placed = shelfManager.PlaceCapsule(fishCapsulePrefabs[fishIndex]);

        if (placed)
        {
            money -= price;
            UpdateBalanceText();
            SetMessage(fishNames[fishIndex] + " capsule added to shelf.");
        }
    }

    public void BuyAquarium()
    {
        if (aquariumPurchaseManager == null)
        {
            SetMessage("Aquarium system is missing.");
            return;
        }

        if (!aquariumPurchaseManager.CanBuyAquarium())
        {
            SetMessage("All aquarium slots are already filled.");
            return;
        }

        if (money < aquariumPrice)
        {
            SetMessage("Not enough AquaCredits.");
            return;
        }

        bool bought = aquariumPurchaseManager.BuyNextAquarium();

        if (bought)
        {
            money -= aquariumPrice;
            UpdateBalanceText();
            SetMessage("New aquarium installed.");
        }
    }

    public void BuyFood()
    {
        if (money < foodPrice)
        {
            SetMessage("Not enough AquaCredits.");
            return;
        }

        if (foodPackPrefab == null)
        {
            SetMessage("Food prefab is missing.");
            return;
        }

        if (playerCarry == null)
        {
            SetMessage("Player carry system is missing.");
            return;
        }

        bool pickedUp = playerCarry.PickUpFoodFromShop(foodPackPrefab);

        if (!pickedUp)
        {
            SetMessage("Your hands are full.");
            return;
        }

        money -= foodPrice;
        UpdateBalanceText();

        SetMessage("Fish food purchased. Carry it to a hungry aquarium.");
    }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateBalanceText();
        SetMessage("Profit received: +$" + amount);
    }

    public void SetMessage(string message)
    {
        if (messageText != null)
        {
            messageText.text = message;
        }

        Debug.Log(message);
    }

    void UpdateBalanceText()
    {
        if (balanceText != null)
        {
            balanceText.text = "Balance: $" + money;
        }
    }
}