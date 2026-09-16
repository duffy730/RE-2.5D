using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 2f;
    public bool podeMover = true;

    private PlayerControle controls;
    private Vector2 moveInput;
    private CharacterController controller;

    // Última direção de movimento/mira em coordenadas do mundo
    private Vector3 aimDirection = Vector3.forward;

    [Header("Animator")]
    private Animator animator;

    [Header("Life")]
    [SerializeField] private int maxLife = 100;
    public int currentLife;

    [Header("Run")]
    [SerializeField] private bool correndo = false;

    [Header("Gravity")]
    [SerializeField] private float gravity = -20f;
    private float velocityY;

    [Header("Inventory")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private float distanciaInteracao = 2f;

    [Header("Shoot")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 20f;

    [Header("Shoot Cooldown")]
    [SerializeField] private float shootCooldown = 0.2f;
    private float nextShootTime;

    [Header("Shoot Aim")]
    [SerializeField] private float aimMaxDistance = 100f;
    [SerializeField] private LayerMask aimHitMask = ~0;

    [Header("Aim Lock")]
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float aimRadius = 7f;
    [SerializeField] private float lockAngle = 25f;

    private bool aiming;
    public bool IsAiming => aiming;
    private Transform lockedTarget;

    [Header("Ammo")]
    [SerializeField] public int maxAmmo = 30;
    public int currentAmmo = 0;

    [Header("Crosshair")]
    [SerializeField] private GameObject crosshair;

    [Header("Magazine")]
    [SerializeField] private int magazineSize = 6;
    public int magazineAmmo = 0;

    [Header("Reload")]
    [SerializeField] private float reloadTime = 1f;
    public bool isReloading;

    private void Awake()
    {
        controls = new PlayerControle();

        // MOVIMENTO
        controls.Player.Move.performed += ctx =>
        {
            moveInput = ctx.ReadValue<Vector2>();
        };

        controls.Player.Move.canceled += ctx =>
        {
            moveInput = Vector2.zero;
        };

        // CORRER
        controls.Player.Run.performed += ctx =>
        {
            if (correndo == false)
            {
                Correr();
            }
            else
            {
                PararDeCorrer();
            }
                
        };

        // INTERAÇÃO
        controls.Player.Interact.performed += ctx =>
        {
            Interagir();
        };

        // TIRO
        controls.Player.Shoot.performed += ctx =>
        {
            Shoot();
        };

        // MIRA
        controls.Player.AimMode.performed += ctx =>
        {
            aiming = true;


            if (crosshair != null)
                crosshair.SetActive(true);
        };

        controls.Player.AimMode.canceled += ctx =>
        {
            aiming = false;
            lockedTarget = null;


            if (crosshair != null)
                crosshair.SetActive(false);
        };

        // RECARGA
        controls.Player.Reload.performed += ctx =>
        {
            Reload();
        };
    }

    private void OnEnable()
    {
        controls?.Enable();
    }

    private void OnDisable()
    {
        controls?.Disable();
    }

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        currentLife = maxLife;

        if (crosshair != null)
        {
            crosshair.SetActive(false);
        }

        if (inventory == null)
        {
            Debug.LogError("Inventory não encontrado no Player!");
        }

        if (animator == null)
        {
            Debug.LogError("Animator não encontrado no Player!");
        }
    }

    private void Update()
    {
        HandleAim();

        if (!podeMover)
        {
            UpdateAnimations(0f);
            return;
        }

        HandleMovement();
        UpdateAnimations(moveInput.magnitude);
    }

    private void LateUpdate()
    {
        RotatePlayerToCamera();
    }

    // =========================================================
    // MOVIMENTO
    // =========================================================

    private void HandleMovement()
    {
        Vector2 input = moveInput.normalized;

        // Direção da câmera
        Transform cameraTransform = Camera.main.transform;

        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        // Movimento relativo à câmera
        Vector3 moveDirection =
            cameraForward * input.y +
            cameraRight * input.x;

        if (moveDirection.sqrMagnitude > 1f)
        {
            moveDirection.Normalize();
        }

        if (correndo == true && moveInput.sqrMagnitude == 0)
        {
            PararDeCorrer();
        }

        // Guarda a direção real do movimento
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            aimDirection = moveDirection.normalized;
        }

        // Gravidade
        if (controller.isGrounded && velocityY < 0f)
        {
            velocityY = -2f;
        }

        velocityY += gravity * Time.deltaTime;

        Vector3 finalMove = moveDirection * speed;
        finalMove.y = velocityY;

        controller.Move(finalMove * Time.deltaTime);
    }

    public void Correr()
    {
        if (correndo == false && moveInput.sqrMagnitude > 0.01f)
        {
            correndo = true;
            speed = 4f;
        }
    }

    public void PararDeCorrer()
    {
        if (correndo == true)
        {
            correndo = false;
            speed = 2f;
        }
    }

    // =========================================================
    // ROTAÇÃO DO PLAYER
    // =========================================================

    private void RotatePlayerToCamera()
    {
        if (Camera.main == null)
            return;

        Vector3 cameraForward = Camera.main.transform.forward;

        cameraForward.y = 0f;

        if (cameraForward.sqrMagnitude < 0.01f)
            return;

        cameraForward.Normalize();

        transform.forward = cameraForward;
    }

    // =========================================================
    // ANIMAÇÃO
    // =========================================================

    private void UpdateAnimations(float movementSpeed)
    {
        if (animator == null)
            return;

        // Passa o parâmetro de mira para o Animator controlar as transições de estado
        animator.SetBool("isAiming", aiming);

        /*
         * Converte a direção do mundo para a direção
         * relativa ao Player.
         *
         * Isso permite que o Blend Tree funcione
         * independente da rotação do personagem.
         */
        if (aimDirection.sqrMagnitude > 0.01f)
        {
            Vector3 localDirection =
                transform.InverseTransformDirection(
                    aimDirection.normalized
                );

            animator.SetFloat(
                "MoveX",
                localDirection.x
            );

            animator.SetFloat(
                "MoveY",
                localDirection.z
            );
        }

        // Simplificado: Define a velocidade de movimento atual
        animator.SetFloat(
            "Speed",
            movementSpeed
        );
    }

    // =========================================================
    // INTERAÇÃO
    // =========================================================

    private void Interagir()
    {
        Collider[] colliders =
            Physics.OverlapSphere(
                transform.position,
                distanciaInteracao
            );

        foreach (Collider collider in colliders)
        {
            ItemColetavel item =
                collider.GetComponent<ItemColetavel>();

            if (item != null)
            {
                item.Coletar(inventory);
                break;
            }
        }
    }

    // =========================================================
    // CONTROLE DE MOVIMENTO
    // =========================================================

    public void SetMovimento(bool estado)
    {
        podeMover = estado;

        moveInput = Vector2.zero;

        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
        }
    }

    // =========================================================
    // MIRA
    // =========================================================

    private void HandleAim()
    {
        if (!aiming)
            return;

        if (Camera.main == null)
            return;

        // Direção para onde a câmera está olhando
        Vector3 cameraDirection = Camera.main.transform.forward;

        cameraDirection.y = 0f;

        if (cameraDirection.sqrMagnitude < 0.01f)
            return;

        cameraDirection.Normalize();

        aimDirection = cameraDirection;

        // Procura inimigo próximo da direção da mira
        FindTarget();
    }

    private void FindTarget()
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
            Vector3 direction =
                enemy.transform.position -
                transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.01f)
                continue;

            direction.Normalize();

            float angle =
                Vector3.Angle(
                    aimDirection,
                    direction
                );

            if (angle < bestAngle)
            {
                bestAngle = angle;
                lockedTarget = enemy.transform;
            }
        }

        if (lockedTarget != null)
        {
            Vector3 targetDirection =
                lockedTarget.position -
                firePoint.position;

            targetDirection.y = 0f;

            if (targetDirection.sqrMagnitude > 0.01f)
            {
                aimDirection =
                    targetDirection.normalized;
            }
        }
    
    }

    // =========================================================
    // TIRO
    // =========================================================

    private void Shoot()
    {
        if (isReloading)
            return;

        if (!aiming)
            return;

        if (magazineAmmo <= 0)
        {
            Debug.Log("Sem munição");
            return;
        }

        if (Time.time < nextShootTime)
            return;

        if (bulletPrefab == null || firePoint == null)
        {
            Debug.LogError("BulletPrefab ou FirePoint não configurado.");
            return;
        }

        nextShootTime = Time.time + shootCooldown;

        magazineAmmo--;

        // Direção real: do cano até onde a crosshair está mirando
        Vector3 targetPoint = GetShootTargetPoint();
        Vector3 shootDirection = (targetPoint - firePoint.position).normalized;

        GameObject bullet =
            Instantiate(
                bulletPrefab,
                firePoint.position,
                Quaternion.LookRotation(shootDirection)
            );

        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = shootDirection * bulletSpeed;
        }

        Debug.Log("Munição: " + magazineAmmo + "/" + magazineSize);
    }

    // =========================================================
    // PONTO PARA ONDE A CROSSHAIR ESTÁ MIRANDO
    // =========================================================

    private Vector3 GetShootTargetPoint()
    {
        // Se tem um inimigo travado (aim lock), mira direto nele
        if (lockedTarget != null)
        {
            return lockedTarget.position + Vector3.up * 1f;
        }

        Camera cam = Camera.main;

        if (cam == null)
            return firePoint.position + firePoint.forward * aimMaxDistance;

        // Raio saindo do centro exato da tela (onde a crosshair fica)
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(
                ray,
                out RaycastHit hit,
                aimMaxDistance,
                aimHitMask,
                QueryTriggerInteraction.Ignore))
        {
            return hit.point;
        }

        // Se não acertou nada, mira num ponto bem à frente
        return ray.origin + ray.direction * aimMaxDistance;
    }

    // =========================================================
    // RECARGA
    // =========================================================

    private void Reload()
    {
        if (isReloading)
            return;

        if (magazineAmmo >= magazineSize)
            return;

        if (currentAmmo <= 0)
            return;

        StartCoroutine(ReloadCoroutine());
    }

    private IEnumerator ReloadCoroutine()
    {
        isReloading = true;

        Debug.Log("Recarregando...");

        yield return new WaitForSeconds(reloadTime);

        int bulletsNeeded =
            magazineSize - magazineAmmo;

        int bulletsToLoad =
            Mathf.Min(
                bulletsNeeded,
                currentAmmo
            );

        magazineAmmo += bulletsToLoad;
        currentAmmo -= bulletsToLoad;

        isReloading = false;

        Debug.Log(
            "Pente: " +
            magazineAmmo +
            "/" +
            magazineSize
        );
    }

    // =========================================================
    // DEBUG
    // =========================================================

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            distanciaInteracao
        );

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            aimRadius
        );
    }
}