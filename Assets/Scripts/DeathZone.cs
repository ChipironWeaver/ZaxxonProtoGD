using System;
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [SerializeField] private string _playerTag = "Player";

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(_playerTag))
        {
            Debug.Log("boom");
            Destroy(other.gameObject);
        }
    }
}
