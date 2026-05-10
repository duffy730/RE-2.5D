using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel;
    private PlayerControle controls;
    private PlayerController player;

    private bool inventarioAtivo = false;
    public bool congelar = false;

    private void Awake()
    {
        controls = new PlayerControle();

        controls.Player.Inventory.performed += ctx => ToggleInventory();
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
        inventoryPanel.SetActive(false);

        player = FindObjectOfType<PlayerController>();
    }

    void Update() 
    {
        if (inventarioAtivo)
        {
            PausarJogo();
            Time.timeScale = 0f;
        }
        else
        {
            RetomarJogo();
            Time.timeScale = 1f;
        }
    }

    void ToggleInventory()
    {
        inventarioAtivo = !inventarioAtivo;

        inventoryPanel.SetActive(inventarioAtivo);

        if (inventarioAtivo)
        {
            Time.timeScale = 0f;

            player.SetMovimento(false);

            /* Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true; */
        }
        else
        {
            Time.timeScale = 1f;

            player.SetMovimento(true);

            /* Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false; */
        }
    }

    void RetomarJogo()
    {
        congelar = false;
    }

    void PausarJogo()
    {
        congelar = true;
    }
}
