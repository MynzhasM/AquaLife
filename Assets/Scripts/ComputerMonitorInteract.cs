using UnityEngine;
using TMPro;

public class ComputerMonitorInteract : MonoBehaviour
{
    [Header("Monitor")]
    public CareMonitorManager careMonitorManager;

    [Header("Hint")]
    public TMP_Text hintText;

    private bool playerNear = false;

    void Update()
    {
        if (!playerNear)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            HideHint();

            if (careMonitorManager != null)
            {
                careMonitorManager.OpenMonitor();
            }
            else
            {
                Debug.LogError("CareMonitorManager is missing!");
            }
        }
    }

    void LateUpdate()
    {
        if (playerNear)
        {
            ShowHint("[E] Open AquaLife Care Monitor");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Monitor trigger entered by: " + other.name);

        if (other.CompareTag("Player"))
        {
            playerNear = true;
            Debug.Log("Player near monitor computer.");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            HideHint();
            Debug.Log("Player left monitor computer.");
        }
    }

    void ShowHint(string message)
    {
        if (hintText == null)
        {
            Debug.LogWarning("HintText is missing on ComputerMonitorInteract.");
            return;
        }

        hintText.text = message;
        hintText.gameObject.SetActive(true);
    }

    void HideHint()
    {
        if (hintText == null)
            return;

        hintText.text = "";
        hintText.gameObject.SetActive(false);
    }
}