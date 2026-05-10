using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Referências")]
    public Transform player;
    private PlayerHealth playerHealth;


    [Header("Movimento")]
    public float speed = 3f;
    public float stopDistance = 1.5f;

    [Header("Detecção")]
    public float detectionRange = 10f;

    [Header("Ataque")]
    public int damage = 35;
    public float attackCooldown = 1f;
    private float attackTimer;

    private CharacterController controller;
    private Animator animator;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        //animator = GetComponent<Animator>();

        // procura automaticamente o player
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }

        playerHealth = player.GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (player == null) return;

        // distância até o player
        float distance = Vector3.Distance(transform.position, player.position);

        // verifica se o player está perto
        if (distance <= detectionRange)
        {
            FollowPlayer(distance);
        }
        else
        {
            Idle();
        }

        // sprite olha pra câmera
        transform.forward = Camera.main.transform.forward;
    }

    void FollowPlayer(float distance)
    {
        // direção até o player
        Vector3 direction = (player.position - transform.position).normalized;

        // remove inclinação vertical
        direction.y = 0;

        // move somente se não estiver muito perto
        if (distance > stopDistance)
        {
            controller.Move(direction * speed * Time.deltaTime);

            // animação
            //animator.SetFloat("MoveX", direction.x);
            //animator.SetFloat("MoveY", direction.z);
            //animator.SetFloat("Speed", 1f);
        }
        else
        {
            //animator.SetFloat("Speed", 0f);

            Attack();
        }
    }

    void Attack()
    {
        attackTimer += Time.deltaTime;

        if (attackTimer >= attackCooldown)
        {
            attackTimer = 0f;

            playerHealth.TakeDamage(damage);

            Debug.Log("Zumbi atacou!");
        }
    }

    void Idle()
    {
        animator.SetFloat("Speed", 0f);
    }
}