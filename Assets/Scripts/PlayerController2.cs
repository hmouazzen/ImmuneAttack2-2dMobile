using UnityEngine;
using UnityEngine.InputSystem;
 

public class PlayerController2 : MonoBehaviour
{
    private float _speed = 5f;
    public Rigidbody2D _rigidbody;
    private Vector2 _movementInput;

    private Vector2 _smoothedMovementInput;
    private Vector2 _movementInputSmoothDampVelocity;
    
 
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }
 
    private void FixedUpdate()
    {
        _smoothedMovementInput = Vector2.SmoothDamp(
            _smoothedMovementInput,
            _movementInput, 
            ref _movementInputSmoothDampVelocity, 
            0.1f);

        _rigidbody.linearVelocity = _smoothedMovementInput * _speed;
    }   

    public void OnMove(InputValue inputValue)
    {
        _movementInput = inputValue.Get<Vector2>();
    }


}