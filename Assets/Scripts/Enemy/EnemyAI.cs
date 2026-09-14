using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Referências")]
    public Transform player;

    private PlayerHealth playerHealth;

    [Header("Movimento")]
    public float speed = 1f;
    public float stopDistance = 1.5f;

    [Header("Gravidade")]
    public float gravity = -20f;
    private float verticalVelocity;

    [Header("Detecção")]
    public float detectionRange = 10f;

    [Header("Ataque")]
    public int damage = 60;
    public float attackCooldown = 1f;

    private float attackTimer;

    private CharacterController controller;
    private Animator animator;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        animator = GetComponentInChildren<Animator>();

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }

        playerHealth = player.GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (player == null) return;

        ApplyGravity();

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            FollowPlayer(distance);
        }
        else
        {
            Idle();
        }

        if (Camera.main != null)
        {
            transform.forward = Camera.main.transform.forward;
        }
    }

    void FollowPlayer(float distance)
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;

        Vector3 move = Vector3.zero;

        if (distance > stopDistance)
        {
            move = direction * speed;

            if (animator != null)
            {
                animator.SetFloat("MoveX", direction.x);
                animator.SetFloat("MoveY", direction.z);
                animator.SetFloat("Speed", 1f);
            }
        }
        else
        {
            if (animator != null)
            {
                animator.SetFloat("Speed", 0f);
            }

            Attack();
        }

        // gravidade
        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);
    }

    void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;
    }

    void Attack()
    {
        attackTimer += Time.deltaTime;

        if (attackTimer >= attackCooldown)
        {
            attackTimer = 0f;

            if (animator != null)
            {
                animator.SetTrigger("Atack");
            }

            playerHealth.TakeDamage(damage);

            Debug.Log("Zumbi atacou!");
        }
    }

    void Idle()
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
        }

        Vector3 gravityMove = Vector3.zero;
        gravityMove.y = verticalVelocity;

        controller.Move(gravityMove * Time.deltaTime);
    }
}