using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyHealth : MonoBehaviour
{
    public int life = 70;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        life -= damage;

        Debug.Log("Inimigo tomou dano: " + damage);
        Debug.Log("Vida do inimigo: " + life);

        if (life <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("INIMIGO MORREU");

        Destroy(gameObject);
    }
}
