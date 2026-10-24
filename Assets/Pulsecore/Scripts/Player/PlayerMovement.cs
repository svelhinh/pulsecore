using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody _rb;
    private Vector2 _moveInput;

    private bool _isDashing = false;
    private float _currentDashCooldown = 0f;
    private float _currentDashDuration = 0f;
    private Vector3 _dashDirection;

    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _dashSpeed = 20f;
    [SerializeField] private float _dashDuration = 0.15f;
    [SerializeField] private float _dashCooldown = 1f;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }

    private void OnDash(InputValue value)
    {
        if (!value.isPressed)
            return;

        if (_currentDashCooldown > 0f)
            return;

        if (_moveInput.sqrMagnitude < 0.01f)
            return;

        _dashDirection = new Vector3(
            _moveInput.x,
            0f,
            _moveInput.y
        ).normalized;

        _isDashing = true;
        _currentDashDuration = _dashDuration;
        _currentDashCooldown = _dashCooldown;
    }

    private void Update()
    {
        if (_currentDashCooldown > 0f)
            _currentDashCooldown -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if (_isDashing)
        {
            _rb.linearVelocity = new Vector3(
                _dashDirection.x * _dashSpeed,
                _rb.linearVelocity.y,
                _dashDirection.z * _dashSpeed
            );

            _currentDashDuration -= Time.fixedDeltaTime;

            if (_currentDashDuration <= 0f)
                _isDashing = false;

            return;
        }

        _rb.linearVelocity = new Vector3(
            _moveInput.x * _moveSpeed,
            _rb.linearVelocity.y,
            _moveInput.y * _moveSpeed
        );
    }
}