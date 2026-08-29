using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 5f;
    public ParticleSystem playerParticleSystem;

    Vector2 moveInput;
    Vector2 moveDirection = Vector2.zero;
    private InputAction move;
    private InputAction moveKeyboard;
    // private InputAction fire;
    private LogicScript logic;

    private void Start()
    {
        logic = GameObject.FindWithTag("Logic").GetComponent<LogicScript>();
    }

    private void OnEnable()
    {
        move = new InputAction("Move", binding: "<Gamepad>/leftStick");
        move.Enable();
        // fire = new InputAction("Fire", binding: "<Gamepad>/buttonSouth");
        // fire.Enable();
        moveKeyboard = new InputAction("MoveKeyboard", binding: "<Keyboard>/wasd");
        moveKeyboard.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveKeyboard.Enable();

    }

    private void OnDisable()
    {
        move.Disable();
        // fire.Disable();
        moveKeyboard.Disable();
    }


    void Update()
    {
        if (logic.isGameOver)
        {
            return;
        }
        // moveInput = new Vector2(move.ReadValue<Vector2>().x, move.ReadValue<Vector2>().y);
        // moveDirection = new Vector2(moveInput.x, moveInput.y).normalized;    

        Vector2 gamepadInput = move.ReadValue<Vector2>();
        Vector2 keyboardInput = moveKeyboard.ReadValue<Vector2>();

        moveInput = gamepadInput + keyboardInput;
        moveDirection = moveInput.normalized;

        // flip the player sprite based on the direction
        if (moveDirection.x > 0)
        {
            transform.localScale = new Vector3(0.03f, 0.03f, 0.03f);
        }
        else if (moveDirection.x < 0)
        {
            // transform.localScale = new Vector3(-0.03f, 0.03f, 0.03f);
            transform.localScale = new Vector3(0.03f, 0.03f, 0.03f);
        }

    }

    private void FixedUpdate()
    {
        if (logic.isGameOver)
        {
            return;
        }

        // check if the player is moving out of the screen bounds
        if (transform.position.x < -10.0f)
        {
            transform.position = new Vector2(-10.0f, transform.position.y);
        }
        if (transform.position.x > 3.0f)
        {
            transform.position = new Vector2(3.0f, transform.position.y);
        }

        // add left gravity to the player
        // rb.AddForce(Vector2.left * 0.01f, ForceMode2D.Impulse);

        // rb.linearVelocity = new Vector2(moveDirection.x * moveSpeed, moveDirection.y * moveSpeed);
        rb.linearVelocity = new Vector2(moveDirection.x * moveSpeed, moveDirection.y * moveSpeed);
        // transform.Translate(moveDirection * moveSpeed * Time.deltaTime);
    }    
    

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("virus"))
        {
            Debug.Log("player collision detected");

            if (playerParticleSystem != null)
            {
                logic.addHealth(-20);
                playerParticleSystem.Play();
            }
        }
    }
    
    // when the player collides with the bcell, destroy the bcell
    // private void OnCollisionEnter2D(Collision2D collision)
    // {
    //     if (collision.gameObject.layer == 3)
    //     {
    //         // logic.addScore(1);
    //         Destroy(collision.gameObject);
    //         Debug.Log("Bcell destroyed");
    //     }
    // }
    // public ParticleSystem collisionParticleSystem;
    // public SpriteRenderer sr;
    // public bool isColliding = true;

    // private void OnCollisionEnter2D(Collision2D other)
    // {
    //     if (other.gameObject.CompareTag("bcell1") && isColliding)
    //     {
    //         Debug.Log("Collision detected");
    //         var em = collisionParticleSystem.emission;
    //         var dur = collisionParticleSystem.duration;

    //         em.enabled = true;
    //         collisionParticleSystem.Play();

    //         isColliding = false;
    //         Destroy(sr);
    //         Invoke(nameof(DestroyBCell), dur);

    //         // logic.addScore(100);
    //     }
    // }
    // private void DestroyBCell()
    // {
    //     Destroy(gameObject);
    // }

}

