using UnityEngine;

public class bcellSpawnerScript : MonoBehaviour
{
    public GameObject bcellPrefab;
    public float spawnRate = 9f;
    private float timer = 0.0f;
    public float height = 2.0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnObject();
    }

    // Update is called once per frame
    void Update()
    {

        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        } else 
        {
            spawnObject();
            timer = 0.0f;
        } 
        
    }

    void spawnObject()
    {
        float lowestPoint = transform.position.y - height;
        float highestPoint = transform.position.y + height;
        Instantiate(bcellPrefab, new Vector3(transform.position.x+3, Random.Range(lowestPoint, highestPoint), transform.position.z), transform.rotation);

    }
}
