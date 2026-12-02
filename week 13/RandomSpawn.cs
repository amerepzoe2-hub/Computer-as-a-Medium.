using System.Collections;
using UnityEngine;

public class RandomSpawn : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject Enemy;
    public float minX = -8f;
    public float maxX = 8f;
    public float minTime = 2f;
    public float maxTime = 5f;
    public float spawnY = 4f;
    public bool canSpawn = true;
    void Start()
    {
      StartCoroutine(SpawnEnemy());
    }
    IEnumerator SpawnEnemy()
    {
      while (canSpawn)
        {
            float randomTime = Random.Range(minTime, maxTime);
            yield return new WaitForSeconds(randomTime);
            if (!canSpawn)
                yield break;
            float randomX = Random.Range(minX, maxX);
            Vector2 spawnPosition = new Vector2(randomX, spawnY);
            Instantiate(Enemy, spawnPosition, Quaternion.identity);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
