using UnityEngine;

public class virusSpawnerScript : MonoBehaviour
{
    public GameObject virusPrefab;
    public float spawnRate = 9f;
    public float timer = 0.0f;
    public float height = 2.0f;
    public LogicScript logicScript;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnObject();
        logicScript = GameObject.FindWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        // increment timer by the time passed since last frame
        timer += Time.deltaTime;
        spawnRate = 9.0f / logicScript.gameDifficulty; // at difficulty 1.0f spawnRate is 9.0f, at 2.0f it is 4.5f, at 3.0f it is 3.0f, at 4.0f it is 2.25f, at 5.0f it is 1.8f
        float waitTime = Random.Range(0.0f, logicScript.gameDifficulty);

        if (timer >= spawnRate)
        {
            // create a loop to spawn viruses as the number of viruses increases with difficulty
            for (int i = 0; i < logicScript.gameDifficulty; i++)
            {
                Invoke("spawnObject", waitTime * i);
            }
            timer = 0.0f;
        }
    }
    void spawnObject()
    {
        float lowestPoint = transform.position.y - height;
        float highestPoint = transform.position.y + height;
        Instantiate(virusPrefab, new Vector3(transform.position.x+3, Random.Range(lowestPoint, highestPoint), transform.position.z), transform.rotation);

    }
}
