using UnityEngine;
using TMPro;

public class CareMonitorManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject monitorCanvas;

    [Header("Aquariums")]
    public AquariumManager[] aquariums;

    [Header("Aquarium 1 Texts")]
    public TMP_Text aq1HungerText;
    public TMP_Text aq1HealthText;
    public TMP_Text aq1FishCountText;
    public TMP_Text aq1StatusText;

    [Header("Aquarium 2 Texts")]
    public TMP_Text aq2HungerText;
    public TMP_Text aq2HealthText;
    public TMP_Text aq2FishCountText;
    public TMP_Text aq2StatusText;

    [Header("Aquarium 3 Texts")]
    public TMP_Text aq3HungerText;
    public TMP_Text aq3HealthText;
    public TMP_Text aq3FishCountText;
    public TMP_Text aq3StatusText;

    [Header("Alert")]
    public TMP_Text alertText;

    void Start()
    {
        CloseMonitor();
    }

    void Update()
    {
        if (monitorCanvas != null && monitorCanvas.activeSelf)
        {
            UpdateMonitor();

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseMonitor();
            }
        }
    }

    public void OpenMonitor()
    {
        monitorCanvas.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;

        UpdateMonitor();
    }

    public void CloseMonitor()
    {
        monitorCanvas.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Time.timeScale = 1f;
    }

    void UpdateMonitor()
    {
        UpdateAquariumUI(0, aq1HungerText, aq1HealthText, aq1FishCountText, aq1StatusText);
        UpdateAquariumUI(1, aq2HungerText, aq2HealthText, aq2FishCountText, aq2StatusText);
        UpdateAquariumUI(2, aq3HungerText, aq3HealthText, aq3FishCountText, aq3StatusText);

        UpdateAlertText();
    }

    void UpdateAquariumUI(int index, TMP_Text hungerText, TMP_Text healthText, TMP_Text fishCountText, TMP_Text statusText)
    {
        if (index >= aquariums.Length || aquariums[index] == null || !aquariums[index].gameObject.activeInHierarchy)
        {
            hungerText.text = "-";
            healthText.text = "-";
            fishCountText.text = "-";
            statusText.text = "LOCKED";
            return;
        }

        AquariumStats stats = aquariums[index].GetStats();

        hungerText.text = stats.averageHunger + "%";
        healthText.text = stats.averageHealth + "%";
        fishCountText.text = stats.aliveFish + " / " + stats.maxFish;
        statusText.text = stats.status;
    }

    void UpdateAlertText()
    {
        if (alertText == null)
            return;

        foreach (AquariumManager aquarium in aquariums)
        {
            if (aquarium == null || !aquarium.gameObject.activeInHierarchy)
                continue;

            AquariumStats stats = aquarium.GetStats();

            if (stats.deadFish > 0)
            {
                alertText.text = stats.aquariumName + ": dead fish detected!";
                return;
            }

            if (stats.averageHunger <= 25)
            {
                alertText.text = stats.aquariumName + ": fish are starving!";
                return;
            }

            if (stats.averageHealth <= 50)
            {
                alertText.text = stats.aquariumName + ": fish health is low!";
                return;
            }
        }

        alertText.text = "All aquariums are stable.";
    }
}