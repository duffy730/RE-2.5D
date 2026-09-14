using TMPro;
using UnityEngine;

public class HUDManager : MonoBehaviour
{
    [Header("Ammo UI")]
    public TextMeshProUGUI ammoText;

    private PlayerController player;

    void Start()
    {
        player =
            FindFirstObjectByType<PlayerController>();
    }

    void Update()
    {
        if (player == null)
            return;

        UpdateAmmoUI();
    }

    void UpdateAmmoUI()
    {
        ammoText.text =
            player.magazineAmmo +
            " / " +
            player.currentAmmo;
    }
}