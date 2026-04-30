using Unity.VisualScripting;
using UnityEditor.Rendering.LookDev;
using UnityEngine;

public class PlayerConroller : MonoBehaviour
{
    private PlayerControle Controles;

    [SerializeField] private Vector2 _moveInput;

    private Vector3 _movementDirection;
    private CharacterController _characterController;

    public float _walkSpeed;
    public float _gravity = -9.81f;
    private float _velocityY = -5f;

    private void Awake()
    {
        Controles = new PlayerControle();

        Controles.Player.Move.performed += context => _moveInput = context.ReadValue<Vector2>();
        Controles.Player.Move.canceled += context => _moveInput = Vector2.zero;
    }
     
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
    }

    private void OnEnable()
    {
        Controles.Enable();
    }

    private void OnDisable()
    {
        Controles.Disable();
    }

    void MovePlayer()
    {
        _movementDirection = new Vector3(_moveInput.x, 0f, _moveInput.y).normalized;

        Vector3 horizontalMove = _movementDirection * _walkSpeed;

        if (_movementDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(_movementDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        }

        // Gravidade
        if (_characterController.isGrounded && _velocityY < 0)
        {
            _velocityY = -5f;
        }

        _velocityY += _gravity * Time.deltaTime;

        Vector3 verticalMove = new Vector3(0, _velocityY, 0);

        // Aplica os dois movimentos separados
        _characterController.Move((horizontalMove + verticalMove) * Time.deltaTime);
    }
}
