using UnityEngine;
using UnityEngine.Rendering;

public class Damageable : MonoBehaviour
{
    [SerializeField] private float _maxHealth;
    private float _currentHealth;

    void Start()
    {
        _currentHealth = _maxHealth;
    }
    
    public void OnHit(float dmg)
    {
        _currentHealth -= dmg;
        if (_currentHealth <= 0) Die();
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}
