using UnityEngine;

public class ItemColetavel : MonoBehaviour
{
    public ItemData item;

    [Header("Ammo")]
    public bool isAmmo;
    public int minAmmo = 1;
    public int maxAmmo = 8;

    [Header("Highlight")]
    private Transform player;
    public float distanciaHighlight = 3f;

    private Renderer objectRenderer;

    private Color corOriginal;
    public Color highlightColor = Color.white;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        objectRenderer = GetComponent<MeshRenderer>();

        corOriginal = objectRenderer.material.color;
    }

    private void Update()
    {
        float distancia =
            Vector3.Distance(
                transform.position,
                player.position
            );

        if (distancia <= distanciaHighlight)
        {
            AtivarHighlight();
        }
        else
        {
            DesativarHighlight();
        }
    }

    void AtivarHighlight()
    {
        objectRenderer.material.color = highlightColor;
    }

    void DesativarHighlight()
    {
        objectRenderer.material.color =
            corOriginal;
    }

    public void Coletar(Inventory inventory)
    {
        if (!isAmmo)
        {
            inventory.AdicionarItem(item);
        }

        // Se for munição
        if (isAmmo)
        {
            PlayerController playerShoot = FindFirstObjectByType<PlayerController>();

            if (playerShoot != null)
            {
                int randomAmmo =
                    Random.Range(minAmmo, maxAmmo + 1);

                playerShoot.currentAmmo += randomAmmo;

                // Limite máximo
                if (playerShoot.currentAmmo >
                    playerShoot.maxAmmo)
                {
                    playerShoot.currentAmmo =
                        playerShoot.maxAmmo;
                }


                Debug.Log(
                    "Pegou " +
                    randomAmmo +
                    " munições"
                );
            }
        }

        Destroy(gameObject);
    }
}