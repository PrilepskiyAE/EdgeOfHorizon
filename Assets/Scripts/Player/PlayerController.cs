using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputAction _moveAction;
    [SerializeField] private InputAction _rotationAction;

    [Header("Movement Settings")]
    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _rotationSpeed = 5f;

    private Rigidbody _rb;
    private Vector2 _moveInput;
    private float _turnInput;

    private void Awake()
    {
       _rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _moveAction.Enable();
        _rotationAction.Enable();
    }

    private void OnDisable()
    {
        _moveAction.Disable();
        _rotationAction.Disable();
    }

    void Update()
    {
        _moveInput = _moveAction.ReadValue<Vector2>();
        _turnInput = _rotationAction.ReadValue<float>();
    }

    private void FixedUpdate()
    {
        HandleRotation();
        HandleMovement();
    }

    private void HandleRotation()
    {
        if (Mathf.Abs(_turnInput) > 0.01f)
        {

            float angle = _turnInput * _rotationSpeed * Time.fixedDeltaTime;
            Quaternion deltaRotation = Quaternion.Euler(0f, angle, 0f);

            _rb.MoveRotation(_rb.rotation * deltaRotation);
        }
    }

    private void HandleMovement()
    {

        Vector2 clampedInput = _moveInput;
        if (clampedInput.sqrMagnitude > 1f)
        {
            clampedInput.Normalize();
        }

        Vector3 moveDirection = transform.right * clampedInput.x + transform.forward * clampedInput.y;

        Vector3 targetPosition = _rb.position + moveDirection * (_speed * Time.fixedDeltaTime);
        _rb.MovePosition(targetPosition);

    }

}
