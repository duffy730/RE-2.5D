using UnityEngine;
using System.Collections;

public class TeleportArea : MonoBehaviour
{
    public Transform destino;

    private bool podeTeleportar = true;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && podeTeleportar)
        {
            StartCoroutine(Teleport(other));
        }
    }

    IEnumerator Teleport(Collider player)
    {
        podeTeleportar = false;

        CharacterController controller = player.GetComponent<CharacterController>();

        controller.enabled = false;
        player.transform.position = destino.position;
        controller.enabled = true;

        yield return new WaitForSeconds(1f);

        podeTeleportar = true;
    }
}