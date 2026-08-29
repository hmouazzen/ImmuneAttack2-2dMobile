using UnityEngine;
using UnityEngine.InputSystem;

public class playerShoot : MonoBehaviour
{
    // public Rigidbody2D rb;
    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;
    private InputAction fire;
    private InputAction fireKeyboard;
    private GameObject bullet;
    public Transform firePoint;
    private LogicScript logic;
    AudioManager audioManager;

    void Start()
    {
        // rb = GetComponent<Rigidbody2D>();
        logic = GameObject.FindWithTag("Logic").GetComponent<LogicScript>();
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();
    }
    private void OnEnable()
    {
        fire = new InputAction("Fire", binding: "<Gamepad>/buttonWest");
        fire.Enable(); 
        fireKeyboard = new InputAction("FireKeyboard", binding: "<Keyboard>/space");
        fireKeyboard.Enable();
    }
    private void OnDisable()
    {
        fire.Disable();
        fireKeyboard.Disable();
    }

    void Update()
    {
        if ((fire.triggered || fireKeyboard.triggered) && !logic.isGameOver)
        {
            FireBullet( );
        }
      
    }

    void FireBullet( )
    {
        // Vector3 bulletStartPosition = transform.position - new Vector3(0, 0.25f, 0); // Adjust the y value as needed
        if (firePoint == null)
        {
            Debug.LogError("Fire point is not assigned!");
            return;
        }
        
        audioManager.PlaySFX(audioManager.shootSFX);
        bullet = Instantiate(bulletPrefab, firePoint.position , Quaternion.Euler(0, 0, 90));

        if (transform.localScale.x > 0)
        {
            // Vector3 direction = transform.right; 
            bullet.GetComponent<Rigidbody2D>().linearVelocity = transform.right * bulletSpeed;
            // Debug.Log("Facing Right");
        } else
        {
            // Vector3 direction = transform.right * -1; 
            bullet.GetComponent<Rigidbody2D>().linearVelocity = transform.right * -1 * bulletSpeed;
            // Debug.Log("Facing Left");
        }
    }
    
}
