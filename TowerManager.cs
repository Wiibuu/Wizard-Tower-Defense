using UnityEngine;

public class TowerManager : MonoBehaviour
{

    public int towerHealth = 100;
    public float towerBaseDamageMult = 1;
    public float maxMana = 100;
    public float currentMana = 100;
    public float manaRegenMult = 1;
    public float gold;
    public float iron;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (towerHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    void TakeDamage(int damage)
    {
        towerHealth -= damage;
    }
}
