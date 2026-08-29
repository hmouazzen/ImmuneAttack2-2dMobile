using UnityEngine;

public class virus4Script : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 1.0f;
    public float deadZone = -17.0f;
    public float virusRotationSpeed = 10.0f;
    public Vector3 virusRotation;
    public LogicScript logic;
    public float lastPosition = 15.0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        logic = GameObject.FindWithTag("Logic").GetComponent<LogicScript>();
        virusRotation = new Vector3(0, Random.Range(-10.0f, 10.0f), 0);

    }
    void Update()
    {
        speed = logic.gameDifficulty * 1.0f;

        transform.position += (Vector3)Vector2.left * speed * Time.deltaTime;        
        transform.Rotate(virusRotation * virusRotationSpeed * Time.deltaTime);

        if (transform.position.x > (lastPosition))
        {   
            if (transform.position.x > 5.0f)
            {   
                lastPosition = 15.0f;
                rb.linearVelocity = new Vector2(-speed, 0);
            } else
            {
                lastPosition = transform.position.x;
            }
        } else
        {
            lastPosition = transform.position.x;
        }
        
        // check if the bcell is less than the deadZone or greater than 15
        if (transform.position.x < deadZone || transform.position.x > 15)
        { 
            Destroy(gameObject); // destroy the virus
        }
       

    }

    private void OnParticleCollision(GameObject other)
    {
        if (logic == null)
        {
            Debug.LogError("LogicScript is not assigned!");
            return;
        }

        if (transform.position.x < 10.0f )
        {
            logic.addHealth(-1);
        }
    }



    
    
}
