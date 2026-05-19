using UnityEngine;

public class FishIncome : MonoBehaviour
{
    [Header("Income")]
    public int incomeAmount = 2;

    [Header("Fish State")]
    public float hunger = 100f;
    public float health = 100f;
    public bool isDead = false;

    [Header("Decrease Settings")]
    public float hungerDecreasePerSecond = 1f;
    public float healthDecreasePerSecond = 3f;

    [Header("Death Settings")]
    public float disappearAfterDeath = 5f;

    private AquariumManager aquariumManager;

    void Start()
    {
        aquariumManager = GetComponentInParent<AquariumManager>();
    }

    void Update()
    {
        if (isDead)
            return;

        hunger -= hungerDecreasePerSecond * Time.unscaledDeltaTime;
        hunger = Mathf.Clamp(hunger, 0f, 100f);

        if (hunger <= 0f)
        {
            health -= healthDecreasePerSecond * Time.unscaledDeltaTime;
            health = Mathf.Clamp(health, 0f, 100f);
        }

        if (health <= 0f)
        {
            Die();
        }
    }

    public void Feed(float hungerRestore, float healthRestore)
    {
        if (isDead)
            return;

        hunger += hungerRestore;
        health += healthRestore;

        hunger = Mathf.Clamp(hunger, 0f, 100f);
        health = Mathf.Clamp(health, 0f, 100f);

        RefreshAquarium();
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;
        incomeAmount = 0;

        // Stop swimming
        FishSwim swimParent = GetComponentInParent<FishSwim>();
        if (swimParent != null)
        {
            swimParent.enabled = false;
        }

        FishSwim swimChild = GetComponentInChildren<FishSwim>();
        if (swimChild != null)
        {
            swimChild.enabled = false;
        }

        // Stop animations
        Animator[] animators = GetComponentsInChildren<Animator>();
        foreach (Animator animator in animators)
        {
            animator.enabled = false;
        }

        // Make fish gray
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers)
        {
            renderer.material.color = Color.gray;
        }

        // Rotate dead fish
        transform.rotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 180f);

        RefreshAquarium();

        Debug.Log(gameObject.name + " died.");

        // Disappear after delay
        Invoke(nameof(RemoveDeadFish), disappearAfterDeath);
    }

    void RemoveDeadFish()
    {
        RefreshAquariumBeforeDestroy();
        Destroy(gameObject);
    }

    void RefreshAquarium()
    {
        if (aquariumManager == null)
        {
            aquariumManager = GetComponentInParent<AquariumManager>();
        }

        if (aquariumManager != null)
        {
            aquariumManager.RefreshAquariumUI();
        }
    }

    void RefreshAquariumBeforeDestroy()
    {
        if (aquariumManager != null)
        {
            aquariumManager.RefreshAquariumUI();
        }
    }
}