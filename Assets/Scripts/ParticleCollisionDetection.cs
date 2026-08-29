using UnityEngine;

public class ParticleCollisionDetection : MonoBehaviour
{
    private int hitCount = 0;

    private void OnParticleCollision(GameObject other)
    {
        if (other.gameObject.tag == "particle")
        {
            // Destroy(other.gameObject);
            // Destroy(gameObject);
            // count the number of particles collected
            hitCount++;
            Debug.Log("Hit Count: " + hitCount);

        }
    }
}
