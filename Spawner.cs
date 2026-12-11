
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject enemy;

    public float spawnTime = 1f;
    public float timer;
    public float offsetY = 3f;

    private Vector3 offset;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = new Vector3(0f, Random.Range(-offsetY, offsetY), 0f); 
        timer = spawnTime;
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            offset = new Vector3(0f, Random.Range(-offsetY, offsetY), 0f);
            Instantiate(enemy, transform.position + offset, Quaternion.identity);
            timer = spawnTime;
        }
    }
}
