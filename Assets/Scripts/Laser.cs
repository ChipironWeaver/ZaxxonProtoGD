using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private float _damage;
    [SerializeField] private LayerMask _selfLayer;
    [SerializeField] private LayerMask _targetLayer;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == _selfLayer) return;
        if (other.gameObject.layer == _targetLayer)
        {
            if (other.transform.parent.TryGetComponent(out Damageable damageable)) damageable.OnHit(_damage);
        }
        Destroy(gameObject);
    }
}
