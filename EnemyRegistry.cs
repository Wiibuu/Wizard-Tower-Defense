using System.Collections.Generic;
using UnityEngine;

public static class EnemyRegistry
{
    public static List<Enemy> enemies = new List<Enemy>();
    

    public static Enemy GetClosestEnemy(Vector3 position)
    {
        Enemy closest = null;
        float minDist = PlayerStats.Instance.range;

        foreach (Enemy e in enemies)
        {
            if (e == null) continue;

            float dist = (e.transform.position - position).sqrMagnitude;

            if (dist < minDist)
            {
                minDist = dist;
                closest = e;
            }
        }

        return closest;
    }
}