using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;

    private PlayerControle controls;
    private Vector2 moveInput;
    private bool podeMover = true;

    private CharacterController controller;
    private Vector2 lastMoveDirection = Vector2.down;

    [Header("Animator")]
    private Animator animator;

    [Header("Life")]
    public int maxLife = 100;
    public int currentLife;

    [SerializeField] private Inventory inventory;
    public float distanciaInteracao = 2f;

    [Header("Shoot")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed;

    [Header("Shoot Cooldown")]
    public float shootCooldown;
    private float nextShootTime;

    [Header("Aim Lock")]
    public LayerMask enemyLayer;
    public float aimRadius = 7f;
    public float lockAngle = 25f;

    private Vector2 mousePosition;

    private bool aiming;
    private Vector3 aimDirection;
    private Transform lockedTarget;

    private void Awake()
    {
        controls = new PlayerControle();

        controls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        controls.Player.Interact.performed += ctx => Interagir();

        controls.Player.Aim.performed += ctx => mousePosition = ctx.ReadValue<Vector2>();

        controls.Player.AimMode.performed += ctx => aiming = true;

        controls.Player.AimMode.canceled += ctx => aiming = false;

        controls.Player.Shoot.performed += ctx => Shoot();
    }
    private void OnEnable()
    {
        if (controls != null)
        {
            controls.Enable();
        }
    }
    private void OnDisable()
    {
        if (controls != null)
        {
            controls.Disable();
        }
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        currentLife = maxLife;

        if (inventory == null)
        {
            Debug.LogError("Inventory não encontrado no Player!");
        }
    }

    void Update()
    {
        HandleMovement();

        HandleAim();

        #region Movimento
        if (!podeMover)
            return;

        // NORMALIZA O INPUT (evita diagonal mais rápida)
        Vector2 input = moveInput.normalized;

        // MOVIMENTO NO MUNDO 3D
        Vector3 move = new Vector3(input.x, 0f, input.y);

        controller.Move(move * speed * Time.deltaTime);
        #endregion

        // VELOCIDADE DE TRANSIÇÃO
        float currentSpeed = input.magnitude;

        // SALVA A ULTIMA DIREÇÃO DO PLAYER
        if (currentSpeed > 0.1f)
        {
            lastMoveDirection = input;
        }

        // ENVIA PRO ANIMATOR
        animator.SetFloat("MoveX", lastMoveDirection.x);
        animator.SetFloat("MoveY", lastMoveDirection.y);

        animator.SetFloat("Speed", currentSpeed);

        UpdateAnimations();
    }

    void LateUpdate()
    {
        // FAZ O SPRITE OLHAR PRA CÂMERA (2.5D)
        transform.forward = Camera.main.transform.forward;
    }

    void UpdateAnimations()
    {
        Vector2 animDirection = new Vector2(aimDirection.x, aimDirection.z);

        animator.SetFloat("MoveX", animDirection.x );

        animator.SetFloat("MoveY", animDirection.y);

        animator.SetFloat("Speed", moveInput.magnitude);

        animator.SetBool("Aiming", aiming);
    }

    // INTERAÇÃO (COLETAR, VER...)
    void Interagir()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, distanciaInteracao);

        foreach (Collider hit in hits)
        {
            Item item = hit.GetComponent<Item>();

            if (item != null)
            {
                item.Coletar(inventory);
                break;
            }
        }
    }


    public void SetMovimento(bool estado)
    {
        podeMover = estado;

        moveInput = Vector2.zero;

        animator.SetFloat("Speed", 0);
    }

    // 
    void HandleMovement()
    {

        if (aiming)
        {
            moveInput = Vector2.zero;
            return;
        }

        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y).normalized;

        controller.Move(move * speed * Time.deltaTime);

        if (move != Vector3.zero)
        {
            aimDirection = move;
        }
    }

    // MOVIMENTAÇÃO DA MIRA
    void HandleAim()
    {
        if (!aiming)
            return;

        Ray ray = Camera.main.ScreenPointToRay(mousePosition);

        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorld =
                ray.GetPoint(distance);

            aimDirection =
                (mouseWorld - transform.position).normalized;

            aimDirection.y = 0;

            FindTarget();
        }
    }

    void FindTarget()
    {
        lockedTarget = null;

        Collider[] enemies =
            Physics.OverlapSphere(
                transform.position,
                aimRadius,
                enemyLayer
            );

        float bestAngle = lockAngle;

        foreach (Collider enemy in enemies)
        {
            Vector3 dir =
                (enemy.transform.position - transform.position).normalized;

            float angle =
                Vector3.Angle(aimDirection, dir);

            if (angle < bestAngle)
            {
                bestAngle = angle;

                lockedTarget = enemy.transform;
            }
        }

        if (lockedTarget != null)
        {
            aimDirection =
                (lockedTarget.position - transform.position).normalized;

            aimDirection.y = 0;
        }
    }

    // ATIRAR
    void Shoot()
    {
        if (!aiming)
            return;

        if (Time.time < nextShootTime)
            return;

        nextShootTime =
            Time.time + shootCooldown;

        GameObject bullet =
            Instantiate(
                bulletPrefab,
                firePoint.position,
                Quaternion.identity
            );

        Rigidbody rb =
            bullet.GetComponent<Rigidbody>();

        rb.linearVelocity =
            aimDirection.normalized * bulletSpeed;

        bullet.transform.forward =
            aimDirection;
    }
}
