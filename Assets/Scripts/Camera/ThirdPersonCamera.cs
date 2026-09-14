using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Transform target;               // Transform do Player
    [SerializeField] private PlayerController playerController;

    [Header("Sensibilidade")]
    [SerializeField] private float mouseSensitivity = 10f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 20f;

    [Header("Altura do pivô (ombros do player)")]
    [SerializeField] private float pivotHeight = 0.7f;

    [Header("Posição - Normal (atrás e centralizada)")]
    [SerializeField] private Vector3 normalOffset = new Vector3(0f, 0.2f, -3.5f);
    [SerializeField] private float normalFOV = 50f;

    [Header("Posição - Mira (ombro direito)")]
    [SerializeField] private Vector3 aimOffset = new Vector3(0.65f, 0f, -1.3f);
    [SerializeField] private float aimFOV = 60f;

    [Header("Transição Normal <-> Mira")]
    [SerializeField] private float aimTransitionSpeed = 10f;

    [Header("Colisão")]
    [SerializeField] private float collisionRadius = 0.25f;
    [SerializeField] private LayerMask collisionMask;

    private float yaw;
    private float pitch;
    private float aimBlend; // 0 = normal, 1 = mirando
    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();

        if (playerController == null && target != null)
            playerController = target.GetComponent<PlayerController>();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        HandleMouseLook();

        bool aiming = playerController != null && playerController.IsAiming;

        // Só o BLEND do offset é suavizado (transição normal -> ombro).
        // Posição e rotação da câmera em si ficam rígidas, sem lag.
        float targetBlend = aiming ? 1f : 0f;
        aimBlend = Mathf.MoveTowards(aimBlend, targetBlend, Time.deltaTime * aimTransitionSpeed);

        Vector3 desiredOffset = Vector3.Lerp(normalOffset, aimOffset, aimBlend);
        float desiredFOV = Mathf.Lerp(normalFOV, aimFOV, aimBlend);

        Quaternion desiredRotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 pivot = target.position + Vector3.up * pivotHeight;
        Vector3 desiredPosition = pivot + desiredRotation * desiredOffset;

        desiredPosition = HandleCollision(pivot, desiredPosition);

        // Sem SmoothDamp/Slerp aqui: câmera fixa/rígida, como no RE.
        transform.position = desiredPosition;
        transform.rotation = desiredRotation;

        cam.fieldOfView = desiredFOV;
    }

    private void HandleMouseLook()
    {
        Vector2 mouseDelta = Mouse.current != null
            ? Mouse.current.delta.ReadValue()
            : Vector2.zero;

        yaw += mouseDelta.x * mouseSensitivity * Time.deltaTime;
        pitch -= mouseDelta.y * mouseSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    private Vector3 HandleCollision(Vector3 pivot, Vector3 desiredPosition)
    {
        Vector3 direction = desiredPosition - pivot;
        float distance = direction.magnitude;

        if (distance < 0.01f)
            return desiredPosition;

        if (Physics.SphereCast(
                pivot,
                collisionRadius,
                direction.normalized,
                out RaycastHit hit,
                distance,
                collisionMask))
        {
            return pivot + direction.normalized * Mathf.Max(hit.distance - 0.1f, 0.1f);
        }

        return desiredPosition;
    }
}