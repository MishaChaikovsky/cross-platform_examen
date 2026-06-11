using UnityEngine;
using UnityEngine.Events;

public class BaseHealth : MonoBehaviour
{
    [Header("Settings")]
    public float maxHealth = 100f;
    public float currentHealth;
    
    [Header("Visuals")]
    public SpriteRenderer spriteRenderer;
    public Sprite[] damageStates;

    [Header("Events")]
    public UnityEvent OnDeath;
    public UnityEvent<float, float> OnHealthChanged; // (current, max)

    private void Awake()
    {
        currentHealth = maxHealth;
        
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    private void Start()
    {
        UpdateSprite();
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Max(currentHealth - damage, 0f);
        UpdateSprite();
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            OnDeath?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateSprite();
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void UpdateSprite()
    {
        if (spriteRenderer == null || damageStates == null || damageStates.Length == 0)
            return;

        float healthPercent = currentHealth / maxHealth;
        
        int totalSegments = damageStates.Length + 1;
        float segmentSize = 1f / totalSegments;

        for (int i = 0; i < damageStates.Length; i++)
        {
            float threshold = 1f - (segmentSize * (i + 1));
            
            if (healthPercent <= threshold)
            {
                spriteRenderer.sprite = damageStates[i];
            }
        }
    }
}
