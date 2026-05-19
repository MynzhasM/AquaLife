using UnityEngine;
using TMPro;

public class ComputerShopInteract : MonoBehaviour
{
    [Header("Shop")]
    public AquaShopManager shopManager;

    [Header("Hint")]
    public TMP_Text hintText;

    private bool playerNear = false;

    void Update()
    {
        if (playerNear)
        {
            ShowHint("[E] Open AquaLife Market");

            if (Input.GetKeyDown(KeyCode.E))
            {
                HideHint();
                shopManager.OpenShop();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            HideHint();
        }
    }

    void ShowHint(string message)
    {
        if (hintText == null) return;

        hintText.text = message;
        hintText.gameObject.SetActive(true);
    }

    void HideHint()
    {
        if (hintText == null) return;

        hintText.gameObject.SetActive(false);
    }
}