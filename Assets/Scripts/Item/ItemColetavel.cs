using UnityEngine;

public class Item : MonoBehaviour
{
    public ItemData item;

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
        float distancia = Vector3.Distance(transform.position, player.position);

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
        objectRenderer.material.color = corOriginal;
    }

    public void Coletar(Inventory inventory)
    {
        inventory.AdicionarItem(item);
        
        Destroy(gameObject);
    }
}
