using UnityEngine;

public class bullet : MonoBehaviour
{
    public Rigidbody2D rb;
    // define the starting position
    public Vector2 startPosition = Vector2.zero;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = rb.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x > 10.0f || transform.position.x < -10.0f)
        {
            Destroy(gameObject);
            // Debug.Log("Bullet destroyed " + transform.position.x);
        }

        // check how far the bullet has traveled from the origin
        if (Mathf.Abs(rb.position.x - startPosition.x) > 7.0f)
        {
            Destroy(gameObject);
            // Debug.Log("Bullet destroyed " + transform.position.x);
        }


    }
}
