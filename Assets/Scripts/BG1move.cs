using UnityEngine;

public class BG1move : MonoBehaviour
{
    public float speed = 1.0f;
    public float deadZone = -25.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);  
        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
        
    }
}
