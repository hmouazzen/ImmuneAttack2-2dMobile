using UnityEngine;

public class ParticleBurst : MonoBehaviour
{
    public ParticleSystem collisionParticleSystem;
    public SpriteRenderer sr;
    public bool isColliding = true;
    public LogicScript logic;

    void Start()
    {
        logic = GameObject.FindWithTag("Logic").GetComponent<LogicScript>();
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("bullet") && isColliding)
        {
            // Debug.Log("Collision detected");
            var em = collisionParticleSystem.emission;
            var dur = collisionParticleSystem.main.duration;

            // destroy the bullet
            Destroy(other.gameObject);

            em.enabled = true;

            isColliding = false;
            Destroy(sr);
            collisionParticleSystem.Play();
            Invoke(nameof(DestroyBCell), dur);
            // DestroyBCell();

            logic.addHealth(10);
        }
    }
    private void DestroyBCell()
    {
        Destroy(gameObject);
    }
}
