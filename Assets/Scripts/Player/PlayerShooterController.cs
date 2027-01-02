using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooterController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputAction _shootAction;

    [Header("Weapon")]
    [SerializeField] private Transform _weapon;
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private float _bulletSpeed = 25f;
    [SerializeField] private float _shootCooldown = 0.2f;
    [SerializeField] private float _liveBullet = 8f;

    [Header("Animation")]
    [SerializeField] private PlayerAnimationController _animation;

    private float _lastShootTime = -10f;

    private void OnEnable()
    {
        _shootAction.Enable();
    }

    private void OnDisable()
    {
        _shootAction.Disable();
    }

    void Update()
    {
        if (_shootAction.WasPressedThisFrame())
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        {
            if (Time.time - _lastShootTime < _shootCooldown)
                return;

            _lastShootTime = Time.time;

            if (_animation != null)
            {
                _animation.IsShooting = true;
            }

            GameObject bullet = Instantiate(
                _bulletPrefab,
                _weapon.position,
                _weapon.rotation
            );

            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = _weapon.forward * _bulletSpeed;
            }

            Destroy(bullet, _liveBullet);
        }
    }
}
