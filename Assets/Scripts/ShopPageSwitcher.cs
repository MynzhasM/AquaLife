using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopPageSwitcher : MonoBehaviour
{
    [Header("Background Image")]
    public Image websiteBackground;

    [Header("Page Sprites")]
    public Sprite fishPageSprite;
    public Sprite aquariumPageSprite;
    public Sprite foodPageSprite;

    [Header("Button Groups")]
    public GameObject fishButtons;
    public GameObject aquariumButtons;
    public GameObject foodButtons;

    [Header("Message Text")]
    public TMP_Text messageText;

    void Start()
    {
        ShowFishPage();
    }

    public void ShowFishPage()
    {
        websiteBackground.sprite = fishPageSprite;

        fishButtons.SetActive(true);
        aquariumButtons.SetActive(false);
        foodButtons.SetActive(false);

        SetMessage("Choose a fish capsule.");
    }

    public void ShowAquariumPage()
    {
        websiteBackground.sprite = aquariumPageSprite;

        fishButtons.SetActive(false);
        aquariumButtons.SetActive(true);
        foodButtons.SetActive(false);

        SetMessage("Choose a new aquarium.");
    }

    public void ShowFoodPage()
    {
        websiteBackground.sprite = foodPageSprite;

        fishButtons.SetActive(false);
        aquariumButtons.SetActive(false);
        foodButtons.SetActive(true);

        SetMessage("Choose food for your fish.");
    }

    void SetMessage(string message)
    {
        if (messageText != null)
        {
            messageText.text = message;
        }
    }
}