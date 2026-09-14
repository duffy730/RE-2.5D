using UnityEngine;

public class PlayerSpriteDirection : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Transform player;
    [SerializeField] private Camera cameraPrincipal;
    [SerializeField] private Animator animator;

    private void LateUpdate()
    {
        if (player == null || cameraPrincipal == null || animator == null)
            return;

        Vector3 cameraDirection =
            cameraPrincipal.transform.position - player.position;

        cameraDirection.y = 0f;

        if (cameraDirection.sqrMagnitude < 0.001f)
            return;

        cameraDirection.Normalize();

        // Converte a direção da câmera para o espaço local do Player
        Vector3 localDirection =
            player.InverseTransformDirection(cameraDirection);

        // MoveX e MoveY são os parâmetros que seu Animator já utiliza
        animator.SetFloat("MoveX", localDirection.x);
        animator.SetFloat("MoveY", localDirection.z);
    }
}