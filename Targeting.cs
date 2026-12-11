using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Targeting : MonoBehaviour
{
    public List<GameObject> targets = new List<GameObject>();


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            targets.Add(collision.gameObject);
            Debug.Log("ENEMY SPOTTED!");
        }
    }

    public void RemoveEnemy(GameObject enemy)
    {
        if (targets.Contains(enemy))
        {
            targets.Remove(enemy);
        }
    }

    public GameObject GetClosestEnemy()
    {
        if (targets.Count == 0) return null;

        GameObject closest = null;
        float minDistance = Mathf.Infinity;

        foreach (GameObject enemy in targets)
        {
            if (enemy == null) continue;

            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                closest = enemy;
            }
        }

        return closest;
    }
}
