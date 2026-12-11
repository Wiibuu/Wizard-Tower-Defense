using UnityEngine;
using UnityEngine.Rendering;

public class EnemyManager : MonoBehaviour
{
    [Header("Stats")]
    public float moveSpeed = 5f;
    public float maxHealth = 10f;
    public float damage = 10f;

    [Header("References")]
    public Transform tower;

    private Rigidbody2D rb;
    private float health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        tower = GameObject.FindGameObjectWithTag("Tower").transform;
        health = maxHealth;
    }

    private void Update()
    {
        if (health <= 0f)
        {
            Die();
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 dir = (tower.position - transform.position).normalized;

        rb.linearVelocity = dir * moveSpeed;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
    }

    public void Die()
    {
        Targeting targets = FindFirstObjectByType<Targeting>();
        targets.RemoveEnemy(gameObject);
        Destroy(gameObject);
    }
}
