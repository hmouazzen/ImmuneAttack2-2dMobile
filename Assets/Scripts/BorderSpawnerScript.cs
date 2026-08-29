using UnityEngine;

public class BorderSpawnerScript : MonoBehaviour
{
    public GameObject borderPrefab;
    public float spawnRate = 5.95f;
    private float timer = 0f;
    // public float heightOffset = 0f; // 2f

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        // float lowestPoint = transform.position.y - heightOffset;
        // float heightPoint = transform.position.y + heightOffset;

        // Instantiate(borderPrefab, new Vector3(transform.position.x, Random.Range(lowestPoint, heightPoint), transform.position.z), transform.rotation);
        Instantiate(borderPrefab, new Vector3(transform.position.x, transform.position.y), transform.rotation);
    }
}
