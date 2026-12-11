using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ProjectileSpell : MonoBehaviour
{
    [Header("Stats")]
    public float attackSpeed = 2f;
    public float baseDamage = 6f;

    [Header("References")]
    public GameObject proj;
    public Transform firePoint;

    public bool canFire = false;

    void Start()
    {
        StartCoroutine(FireRoutine());
    }

    IEnumerator FireRoutine()
    {
        while (true)
        {
            if (canFire && EnemyRegistry.enemies.Count > 0)
            {
                GameObject target = GetClosestEnemy();

                if (target != null)
                {
                    GameObject attack = Instantiate(proj, firePoint.position, Quaternion.identity);

                    Projectiles projectile = attack.GetComponent<Projectiles>();
                    projectile.target = target;
                    projectile.damage = baseDamage;
                }
            }

            yield return new WaitForSeconds(attackSpeed);
        }
    }

    GameObject GetClosestEnemy()
    {
        GameObject closest = null;
        float minDistance = PlayerStats.Instance.range;

        foreach (Enemy enemy in EnemyRegistry.enemies)
        {
            if (enemy == null) continue;

            float distance = Mathf.Abs(enemy.transform.position.x - firePoint.position.x);

            if (distance < minDistance)
            {
                minDistance = distance;
                closest = enemy.gameObject;
            }
        }

        return closest;
    }
}
