using UnityEngine;
using System;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;

    public float range = 15f;

    [Header("Currency")]
    public int gold = 0;

    [Header("Experience")]
    public int level = 1;
    public float currentXP = 0f;
    public float xpToNextLevel = 10f;

    [Header("Scaling")]
    public float xpGrowth = 1.5f;

    // Events (for UI updates later)
    public static Action onGoldChanged;
    public static Action onXPChanged;
    public static Action onLevelUp;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Update()
    {
        Debug.DrawLine(transform.position, new Vector3(range, transform.position.y, transform.position.z), Color.yellow);

    }

    // 💰 Add Gold
    public void AddGold(int amount)
    {
        gold += amount;
        onGoldChanged?.Invoke();
    }

    // 💥 Spend Gold
    public bool SpendGold(int amount)
    {
        if (gold < amount) return false;

        gold -= amount;
        onGoldChanged?.Invoke();
        return true;
    }

    // ⭐ Add XP
    public void AddXP(float amount)
    {
        currentXP += amount;

        while (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }

        onXPChanged?.Invoke();
    }

    void LevelUp()
    {
        currentXP -= xpToNextLevel;
        level++;

        xpToNextLevel *= xpGrowth;

        Debug.Log("LEVEL UP! Now level " + level);

        onLevelUp?.Invoke();
    }
}