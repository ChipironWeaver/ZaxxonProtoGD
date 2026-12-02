using UnityEngine;
using UnityEngine.UI;

public class FuelManager : MonoBehaviour
{
    [SerializeField] private float _maxFuel;
    private float _currentFuel;
    [SerializeField] private float _fuelDepleteRate;

    [SerializeField] private Image _fuelFillImg;

    // Update is called once per frame
    void Update()
    {
        // _currentFuel = Mathf.Clamp(_currentFuel - _fuelDepleteRate * Time.deltaTime, 0f, _maxFuel);
        // _fuelFillImg.fillAmount = _currentFuel / _maxFuel;
        //
        // if (_currentFuel <= 0) Destroy(gameObject);
    }
}
