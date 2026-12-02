using UnityEngine;
using UnityEngine.Rendering;

public class Damageable : MonoBehaviour
{
    [SerializeField] private float _maxHealth;
    private float _currentHealth;
    
    public void OnHit(float dmg)
    {
        _currentHealth -= dmg;
        Debug.Log("hit, hp left: " + _currentHealth);
        if (_currentHealth <= 0) Die();
    }

    public void Die()
    {
        Debug.Log("ded");
        Destroy(gameObject);
    }
}
