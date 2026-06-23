using System.Collections.Generic;
using UnityEngine;

public class TowerAI : MonoBehaviour
{
    [Header("References")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Animator archerAnim;
    public SpriteRenderer archerSpriteRenderer;
    public Sprite[] upgradeSprites;

    [Header("Settings")]
    public float fireRate = 1f;
    public float rangeIncreasePerLevel = 1f;
    public float damageIncreasePerLevel = 10f;

    private List<GameObject> _enemiesInRange = new List<GameObject>();
    private int _currentLevel = 1;
    private float _fireCountdown = 0f;
    public float damage = 25f;
    private CircleCollider2D _rangeCollider;
    private SpriteRenderer _sr;

    private void Awake()
    {
        _rangeCollider = GetComponent<CircleCollider2D>();
        _sr = GetComponent<SpriteRenderer>();
        BoxCollider2D clickCollider = GetComponent<BoxCollider2D>();
        if (clickCollider == null)
        {
            clickCollider = gameObject.AddComponent<BoxCollider2D>();
            clickCollider.isTrigger = false;

            if (gameObject.name == "Tower_Race3")
            {
                clickCollider.offset = new Vector2(0.1f, 0.1f);
                clickCollider.size = new Vector2(0.4f, 0.4f);
            }
            else if (gameObject.name == "Tower_Race3 (1)")
            {
                clickCollider.offset = new Vector2(0.27f, 0.20f);
                clickCollider.size = new Vector2(0.64f, 0.73f);
            }
            else if (gameObject.name == "Tower_Race3 (2)")
            {
                clickCollider.offset = new Vector2(0.67f, -0.47f);
                clickCollider.size = new Vector2(0.64f, 0.73f);
            }
        }
    }

    private void Update()
    {
        _enemiesInRange.RemoveAll(enemy => enemy == null);

        if (_enemiesInRange.Count > 0)
        {
            if (_fireCountdown <= 0f)
            {
                Shoot(_enemiesInRange[0].transform);
                _fireCountdown = 1f / fireRate;
            }
        }

        if (_fireCountdown > 0f)
        {
            _fireCountdown -= Time.deltaTime;
        }
    }

    private void Shoot(Transform target)
    {
        // Direction and Animation Logic
        Vector3 direction = target.position - transform.position;
        float absX = Mathf.Abs(direction.x);
        float absY = Mathf.Abs(direction.y);

        if (archerAnim != null)
        {
            if (absY > absX) // If further in vertical plane
            {
                if (direction.y > 0)
                    archerAnim.SetTrigger("AttackUp");
                else
                    archerAnim.SetTrigger("AttackDown");
            }
            else // If further in horizontal plane
            {
                archerAnim.SetTrigger("AttackSide");

                if (archerSpriteRenderer != null)
                {
                    // Archer faces LEFT by default:
                    // Flip if enemy is to the RIGHT (x > 0), stay normal if to the LEFT (x < 0).
                    archerSpriteRenderer.flipX = direction.x > 0;
                }
            }
        }

        // Create Bullet
        GameObject bulletGo = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Bullet bullet = bulletGo.GetComponent<Bullet>();

        if (bullet != null)
        {
            bullet.SetTarget(target, damage);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            _enemiesInRange.Add(collision.gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            _enemiesInRange.Remove(collision.gameObject);
        }
    }

    private bool _isUpgrading = false;

    private void OnMouseDown()
    {
        
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D[] hits = Physics2D.RaycastAll(mousePos, Vector2.zero);

        
        foreach (RaycastHit2D hit in hits)
        {
            TowerAI tower = hit.collider.GetComponent<TowerAI>();
            if (tower != null && tower == this)
            {
                
                DoUpgrade();
                return;
            }
        }
    }

    private void DoUpgrade()
    {
        Debug.Log("Tower clicked: " + gameObject.name + " Level: " + _currentLevel);
        if (GameManager.instance == null) return;
        if (_currentLevel >= 3) { GameManager.instance.TriggerNotification("Max level reached!"); return; }
        if (GameManager.instance.SpendGold(20))
        {
            UpgradeTower();
            GameManager.instance.TriggerNotification(gameObject.name + " upgraded to level " + _currentLevel + "!");
        }
        else GameManager.instance.TriggerNotification("Insufficient Gold!");
    }

    private void UpgradeTower()
    {
        _currentLevel++;
        if (upgradeSprites != null && _currentLevel - 1 < upgradeSprites.Length)
        {
            _sr.sprite = upgradeSprites[_currentLevel - 1];
        }
        if (_rangeCollider != null)
        {
            _rangeCollider.radius += rangeIncreasePerLevel;
        }
        damage += damageIncreasePerLevel;
    }
}