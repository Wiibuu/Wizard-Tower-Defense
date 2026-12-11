using UnityEngine;

public class Enemy : MonoBehaviour
{
    

    [Header("Stats")]
    public float moveSpeed = .5f;
    public float maxHealth = 5f;
    public float damage = 10f;
    public int value = 10;
    public int[] monsterMatsRange = { 1, 5 };

    [Header("References")]
    public Transform tower;

    private Rigidbody2D rb;
    private float health;

    void OnEnable()
    {
        // Register enemy globally
        EnemyRegistry.enemies.Add(this);
    }

    void OnDisable()
    {
        
        // Remove enemy when destroyed or disabled
        EnemyRegistry.enemies.Remove(this);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        tower = GameObject.FindGameObjectWithTag("Tower").transform;
        health = maxHealth;
    }

    void Update()
    {
        if (health <= 0f)
        {
            Die();
        }
    }

    void FixedUpdate()
    {
        if (tower == null) return;

        Vector3 dir = (tower.position - transform.position).normalized;
        rb.linearVelocity = dir * moveSpeed;
    }

    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;
    }

    public void Die()
    {
        PlayerStats.Instance.AddGold(value);
        ResourceManager.Instance.AddMonsterMats(monsterMatsRange);
        Destroy(gameObject);
    }
}