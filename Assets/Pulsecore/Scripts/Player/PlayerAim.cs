using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    [SerializeField] private float stickDeadzone = 0.15f;

    private Rigidbody _rb;
    private Quaternion _targetRotation;
    private Camera _camera;
    private Plane _groundPlane;


    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _targetRotation = _rb.rotation;
        _camera = Camera.main;
        _groundPlane = new Plane(Vector3.up, Vector3.zero);
    }

    private void OnAimMouse(InputValue value)
    {
        Vector2 mousePosition = value.Get<Vector2>();

        Ray ray = _camera.ScreenPointToRay(mousePosition);

        if (_groundPlane.Raycast(ray, out float distance))
        {
            Vector3 target = ray.GetPoint(distance);
            Vector3 direction = target - transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude > 0.01f)
                _targetRotation = Quaternion.LookRotation(direction);
        }
    }

    private void OnAimStick(InputValue value)
    {
        Vector2 stick = value.Get<Vector2>();

        if (stick.sqrMagnitude < stickDeadzone * stickDeadzone)
            return;

        Vector3 direction = new Vector3(stick.x, 0f, stick.y);

        _targetRotation = Quaternion.LookRotation(direction);
    }

    private void FixedUpdate()
    {
        _rb.MoveRotation(_targetRotation);
    }
}
