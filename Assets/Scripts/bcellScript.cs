using UnityEngine;

public class bcellScript : MonoBehaviour
{
    public float speed = 2.0f;
    public float deadZone = -13.0f;
    // private int hitCount = 0;
    public LogicScript logic;

    public Vector3 bcellRotation = Vector3.forward;

    void Start()
    {
        logic = GameObject.FindWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += (Vector3.left * speed) * Time.deltaTime; 
        // rotate the bcell
        transform.Rotate(Vector3.forward * 100 * Time.deltaTime);
        // transform.Rotate(bcellRotation * 100 * Time.deltaTime);

        if (transform.position.x > 4)
        {   
            // transform.position = new Vector3(8, transform.position.y, transform.position.z);
            transform.position += (Vector3.left * speed *2) * Time.deltaTime; 
        }
        // check if the bcell is less than the deadZone or greater than 7
        if (transform.position.x < deadZone || transform.position.x > 7)
        { 
            // Debug.Log("Bcell destroyed");
            Destroy(gameObject);
        }
    }

    // private void OnParticleTrigger(GameObject other)
    // private void OnParticleTrigger()
    private void OnParticleCollision(GameObject other)
    {
        
        if (transform.position.x < 3.8f )
        {
            // hitCount++;
            // display the number of hits
            // Debug.Log("Hit count: " + hitCount);
            // Debug.Log("Collision detected");
            logic.addHealth(-1);
        }
    }

    public ParticleSystem collisionParticleSystem;
    public SpriteRenderer sr;
    public bool isColliding = true;

    // private void OnTriggerEnter2D(Collider2D other)
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player") && isColliding)
        {
            // Debug.Log("Collision detected");
            var em = collisionParticleSystem.emission;
            var dur = collisionParticleSystem.main.duration;

            em.enabled = true;
            collisionParticleSystem.Play();

            isColliding = false;
            Destroy(sr);
            Invoke(nameof(DestroyBCell), dur);

            logic.addHealth(100);
        }
    }
    private void DestroyBCell()
    {
        Destroy(gameObject);
    }

   

}
