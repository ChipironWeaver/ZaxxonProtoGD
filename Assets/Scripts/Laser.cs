using DG.Tweening;
using UnityEditor;
using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private float _damage;
    [SerializeField] private float _maxLiveDuration;
    [SerializeField] private string _selfTag;
    [SerializeField] private string _targetTag;

    void Start()
    {
        DOTween.Sequence().AppendInterval(_maxLiveDuration).OnComplete(() =>
        {
            Debug.Log("boom bamm");
            Destroy(gameObject);
           
        });
        Debug.Log("boom");
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(_selfTag)) return;
        
        
        if (other.gameObject.CompareTag(_targetTag))
        {
            if (other.transform.parent.TryGetComponent(out Damageable damageable)) damageable.OnHit(_damage);
        }
        Destroy(gameObject);
    }
}
