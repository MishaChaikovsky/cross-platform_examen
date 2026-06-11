using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float health = 80f;
    public GameObject coinPrefab; // Animation for gold dropped on death

    private float maxHealth;
    private float currentHealth;

    private void Awake()
    {
        maxHealth = health;
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Stop movement and collisions
        if (GetComponent<EnemyAI>() != null) GetComponent<EnemyAI>().enabled = false;
        if (GetComponent<Collider2D>() != null) GetComponent<Collider2D>().enabled = false;

        // Trigger death animation
        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetTrigger("DieTrigger");
        }

        // Drop gold based on deterministic system (2 out of 5 ratio, max 600 limit)
        if (coinPrefab != null && GameManager.instance != null && GameManager.instance.CanDropCoin())
        {
            // Trigger delayed gold collection (0.5s to match coin visual duration)
            GameManager.instance.RewardGoldDelayed(0.5f);
            
            // Spawn coin visual and destroy after 0.5s
            GameObject coin = Instantiate(coinPrefab, transform.position, Quaternion.identity);
            Destroy(coin, 0.5f);
        }
        
        // Destroy object after 1 second to allow animation to play
        Destroy(gameObject, 1f); 
    }
}
