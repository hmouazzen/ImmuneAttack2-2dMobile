using UnityEngine;

public class BGSpawner : MonoBehaviour
{
    public GameObject BGPrefab;
    public float spawnRate = 7f;
    private float timer = 0f;
    void Start()
    {
        SpawnBorder();   
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            SpawnBorder();
            timer = 0;
        }
    }

    void SpawnBorder()
    {
        // Instantiate(borderPrefab, new Vector3(transform.position.x, Random.Range(lowestPoint, heightPoint), transform.position.z), transform.rotation);
        Instantiate(BGPrefab, new Vector3(transform.position.x, transform.position.y), transform.rotation);
    }
}
