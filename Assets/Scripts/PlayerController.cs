using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class PlayerConroller : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;

    private PlayerControle Controls;
    private Vector2 moveInput;

    private CharacterController controller;
    private Animator animator;

    private void Awake()
    {
        Controls = new PlayerControle();

        Controls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        Controls.Player.Move.canceled += ctx => moveInput = Vector2.zero;
    }
    
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        Controls.Enable();
    }

    private void OnDisable()
    {
        Controls.Disable();
    }

    void Update()
    {
        // NORMALIZA O INPUT (evita diagonal mais rápida)
        Vector2 input = moveInput.normalized;

        // MOVIMENTO NO MUNDO 3D
        Vector3 move = new Vector3(input.x, 0f, input.y);

        controller.Move(move * speed * Time.deltaTime);

        // VELOCIDADE DE TRANSIÇÃO
        float currentSpeed = input.magnitude;

        // ENVIA PRO ANIMATOR
        animator.SetFloat("MoveX", input.x);
        animator.SetFloat("MoveY", input.y);
        animator.SetFloat("Speed", currentSpeed);
    }

    void LateUpdate()
    {
        // FAZ O SPRITE OLHAR PRA CÂMERA (2.5D)
        transform.forward = Camera.main.transform.forward;
    }
}
