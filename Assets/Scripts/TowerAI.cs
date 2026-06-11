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

    private void OnMouseDown()
    {
        // Upgrade for 20 gold (legacy logic, GameManager tiered logic is used for buttons)
        if (_currentLevel < 3)
        {
            if (GameManager.instance != null && GameManager.instance.SpendGold(20))
            {
                UpgradeTower();
            }
            else
            {
                Debug.Log("Insufficient Gold!");
            }
        }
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
