using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFire : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float _fireRate = 0.25f;
    [SerializeField] private float _bulletSpeed = 10f;

    private bool _isFiring = false;
    private float _timeSinceLastFire = 0f;

    private void OnFire(InputValue value)
    {
        if (value.isPressed)
            _isFiring = true;
        else
            _isFiring = false;
    }

    private void Update()
    {
        if (GameManager.Instance.CurrentState != GameState.Playing)
        {
            _isFiring = false;
            return;
        }

        if (_isFiring)
        {
            _timeSinceLastFire += Time.deltaTime;
            if (_timeSinceLastFire >= _fireRate)
            {
                _timeSinceLastFire = 0f;
                var bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
                var rb = bullet.GetComponent<Rigidbody>();
                rb.linearVelocity = firePoint.up * _bulletSpeed;
            }
        }
    }
}
