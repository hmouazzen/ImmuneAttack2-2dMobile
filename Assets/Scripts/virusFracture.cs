using UnityEngine;

public class VirusFracture : MonoBehaviour
{
    public GameObject OriginalObject;
    public GameObject fracturedObject;
    public bool isColliding = true;
    public LogicScript logic;
    AudioManager audioManager;

    void Start()
    {
        logic = GameObject.FindWithTag("Logic").GetComponent<LogicScript>();
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("bullet") && isColliding)
        {
            // Debug.Log("Collision detected");

            if (OriginalObject != null)
            {
                // define variables to hold position and rotation
                Vector3 originalObjectTransformPos;
                Quaternion originalObjectRotation;
                originalObjectTransformPos = OriginalObject.transform.position;
                originalObjectRotation = OriginalObject.transform.rotation;

                OriginalObject.SetActive(false);
                audioManager.PlaySFX(audioManager.explosionSFX);

                if (fracturedObject != null)
                {
                    // Debug.Log("Instantiating fractured object");

                    GameObject fractObj = Instantiate(fracturedObject, originalObjectTransformPos, originalObjectRotation);

                    // add health
                    logic.addHealth(10);
                    // add score
                    logic.addScore(10);

                    foreach (Transform t in fractObj.transform)
                    {
                        var rb = t.GetComponent<Rigidbody>();
                        if (rb != null)
                        {
                            // Apply a random force to each piece
                            Vector2 randomForce = new Vector2(Random.Range(-100, 100), Random.Range(-100, 100));
                            rb.AddForce(randomForce);
                            // add force to the right
                            rb.AddForce(Vector2.right * Random.Range(50f, 150f));
                            // rb.AddExplosionForce(Random.Range(50f, 150f), originalObjectTransformPos, Random.Range(1f, 5f));
                            // Apply torque to each piece
                            // rb.AddTorque(Random.Range(-100, 100));
                            // rb.AddForce(OriginalObject.transform.up * Random.Range(50f, 150f));

                        }

                    }
                    Destroy(fractObj, 1f);
                }
                Destroy(OriginalObject);
                // Destroy(other.gameObject); // destroy the bullet
                isColliding = false; // prevent further collisions
                // Destroy the bullet after a short delay to allow for any effects
                if (other.gameObject != null)
                {
                    Destroy(other.gameObject, 0.1f);
                }

            }
        }
        else if (other.gameObject.CompareTag("Player") && isColliding)
        {
            Debug.Log("Collision detected: Player");
            
                if (OriginalObject != null)
            {
                // define variables to hold position and rotation
                Vector3 originalObjectTransformPos;
                Quaternion originalObjectRotation;
                originalObjectTransformPos = OriginalObject.transform.position;
                originalObjectRotation = OriginalObject.transform.rotation;

                OriginalObject.SetActive(false);
                audioManager.PlaySFX(audioManager.explosionSFX);

                if (fracturedObject != null)
                {
                    // Debug.Log("Instantiating fractured object");

                    GameObject fractObj = Instantiate(fracturedObject, originalObjectTransformPos, originalObjectRotation);

                    // add health
                    logic.addHealth(10);
                    // add score
                    logic.addScore(10);

                    foreach (Transform t in fractObj.transform)
                    {
                        var rb = t.GetComponent<Rigidbody>();
                        if (rb != null)
                        {
                            // Apply a random force to each piece
                            Vector2 randomForce = new Vector2(Random.Range(-100, 100), Random.Range(-100, 100));
                            rb.AddForce(randomForce);
                            // add force to the right
                            rb.AddForce(Vector2.right * Random.Range(50f, 150f));
                            // rb.AddExplosionForce(Random.Range(50f, 150f), originalObjectTransformPos, Random.Range(1f, 5f));
                            // Apply torque to each piece
                            // rb.AddTorque(Random.Range(-100, 100));
                            // rb.AddForce(OriginalObject.transform.up * Random.Range(50f, 150f));

                        }

                    }
                    Destroy(fractObj, 1f);
                }
                Destroy(OriginalObject);
                // Destroy(other.gameObject); // destroy the bullet
                isColliding = false; // prevent further collisions

            }
        }
    }

}
