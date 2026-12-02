using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private float _moveSpeed;
    [SerializeField] private Vector2 _yPositionClamp;
    [SerializeField] private Vector2 _zPositionClamp;
    [Header("Camera")] 
    [SerializeField] private float _cameraSpeed;
    public bool isScrolling;
    [SerializeField] private Transform _cameraFollowPoint;
    private Rigidbody _rb;
    private Vector2 _moveInput;
    
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void OnDestroy()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void Update()
    {
        
        
        Vector3 velocity = new Vector3((isScrolling ? 1 : 0) * _cameraSpeed * Time.deltaTime
            , _moveInput.y * _moveSpeed * Time.deltaTime 
            , _moveInput.x * _moveSpeed * -1* Time.deltaTime );
        
        transform.position = new Vector3(transform.position.x + velocity.x,
            Mathf.Clamp(transform.position.y + velocity.y,_yPositionClamp.x, _yPositionClamp.y) , 
            Mathf.Clamp(transform.position.z + velocity.z,_zPositionClamp.x, _zPositionClamp.y) );

        _cameraFollowPoint.position = new Vector3(_cameraFollowPoint.position.x + velocity.x, 
            _cameraFollowPoint.position.y, _cameraFollowPoint.position.z) ;
        
        // Tilt
        if (_moveInput.y > .1f) transform.localEulerAngles = new Vector3(0, 0, 20);
        else if (_moveInput.y < -.1f) transform.localEulerAngles = new Vector3(0, 0, -20);
        else transform.localEulerAngles = Vector3.zero;
    }


    public void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
        // Debug.Log(_moveInput);
    }
}
