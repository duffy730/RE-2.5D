using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    public float maxHealth = 100;
    private float currentHealth;

    [Header("HUD Circular")]
    public Image healthCircle;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHUD();
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        Debug.Log("Player tomou dano: " + damage);
        Debug.Log("Vida atual: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }

        UpdateHUD();
    }

    public void Heal(float amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHUD();
    }

    void UpdateHUD()
    {
        healthCircle.fillAmount = currentHealth / maxHealth;
    }

    void Die()
    {
        Debug.Log("PLAYER MORREU");

        // desativa player
        gameObject.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}