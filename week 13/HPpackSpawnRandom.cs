using UnityEngine;

public class HPpackSpawnRandom : MonoBehaviour
{

    public GameObject HealthPack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int randomInt = Random.Range(1, 1001 + 1);
        if (randomInt == 6)
        {
            SpawnObject();
        }

    }

    public void SpawnObject()
    {
        Instantiate(HealthPack, transform.position, Quaternion.identity);
    }
}
