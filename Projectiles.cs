using UnityEngine;

public class Projectiles : MonoBehaviour
{
    public float speed = 10f;
    public float damage;
    public GameObject target;

    private Vector3 lastKnownPos;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; // ensure no gravity
    }

    void FixedUpdate()
    {
        if (target != null)
        {
            lastKnownPos = target.transform.position;
        }


        Vector3 dir = lastKnownPos - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // Move forward in the current facing direction
        rb.linearVelocity = transform.right * speed;

        if (target == null && dir.magnitude < 0.2f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<Enemy>().TakeDamage(damage);
            Destroy(gameObject);
        }
    }

}
