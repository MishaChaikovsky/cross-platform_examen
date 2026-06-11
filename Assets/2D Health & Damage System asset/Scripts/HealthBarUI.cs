using UnityEngine;
using UnityEngine.UI;

namespace ThomasDev.HealthSystem
{
    [DisallowMultipleComponent]
    public class HealthBarUI : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Image image;
        [SerializeField] private GameObject gameobject;

        private BaseHealth health;

        private void Awake()
        {
            if (gameobject == null) gameobject = this.gameObject;
            gameobject.TryGetComponent<BaseHealth>(out health);
        }

        private void Start()
        {
            if (health != null)
            {
                health.OnHealthChanged.AddListener(OnHealthChanged);
                // İlk değerleri güncelle
                OnHealthChanged(health.currentHealth, health.maxHealth);
            }
            else
            {
                Debug.LogWarning("HealthBarUI: BaseHealth component not found on " + gameobject.name);
            }
        }

        private void OnHealthChanged(float healthCurr, float healthMax)
        {
            if (image != null && healthMax > 0)
            {
                image.fillAmount = healthCurr / healthMax;
            }
        }
    }
}
