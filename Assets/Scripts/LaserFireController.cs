using UnityEngine;
using UnityEngine.InputSystem;

public class LaserFireController : MonoBehaviour
{
    [SerializeField] private float _fireCooldown;
    private float _fireCooldownTimer;

    [Header("Projectile")]
    [SerializeField] private GameObject _laserPrefab;
    [SerializeField] private float _laserSpeed;

    void Update()
    {
        _fireCooldownTimer += Time.deltaTime;
    }
    
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed && _fireCooldownTimer >= _fireCooldown) Fire();
    }

    private void Fire()
    {
        GameObject laser = Instantiate(_laserPrefab, transform.position + Vector3.right, Quaternion.Euler(0, 0, 90));
        laser.GetComponent<Rigidbody>().linearVelocity = Vector3.right * _laserSpeed;
        
        _fireCooldownTimer = 0f;
    }
}
