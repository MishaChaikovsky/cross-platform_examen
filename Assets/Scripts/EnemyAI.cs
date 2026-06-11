using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 2f;
    public string targetPathName = "Path_Red"; // Name of the path to follow
    private Transform[] waypoints;
    private int currentWaypointIndex = 0;
    private Animator anim;
    private SpriteRenderer spriteRenderer; // Reference to flip the sprite
    private bool isAttacking = false;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>(); // Automatically get SpriteRenderer
    }

    private void Start()
    {
        // Find the determined path in the scene
        GameObject pathParent = GameObject.Find(targetPathName);
        
        if (pathParent != null)
        {
            // Assign all children to the waypoints array
            int childCount = pathParent.transform.childCount;
            waypoints = new Transform[childCount];

            for (int i = 0; i < childCount; i++)
            {
                waypoints[i] = pathParent.transform.GetChild(i);
            }
        }
        else
        {
            Debug.LogWarning("Enemy could not find '" + targetPathName + "' object!");
        }
    }

    private void Update()
    {
        // If not attacking and waypoints exist, move
        if (!isAttacking && waypoints != null && waypoints.Length > 0)
        {
            if (currentWaypointIndex < waypoints.Length)
            {
                Vector2 targetPosition = waypoints[currentWaypointIndex].position;

                // Calculate directions
                float dirX = targetPosition.x - transform.position.x;
                float dirY = targetPosition.y - transform.position.y;

                if (anim != null)
                {
                    // If vertical movement is greater than horizontal and moving down
                    if (Mathf.Abs(dirY) > Mathf.Abs(dirX) && dirY < -0.01f)
                    {
                        anim.SetBool("isWalkingDown", true);
                    }
                    else
                    {
                        anim.SetBool("isWalkingDown", false);

                        // Horizontal orientation (Flip)
                        if (spriteRenderer != null)
                        {
                            if (dirX > 0.01f) // Moving right
                            {
                                spriteRenderer.flipX = true;
                            }
                            else if (dirX < -0.01f) // Moving left
                            {
                                spriteRenderer.flipX = false;
                            }
                        }
                    }
                }

                transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

                // Check if destination reached
                if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
                {
                    currentWaypointIndex++;
                }
            }
            else
            {
                // Path finished, reached the castle
                StartAttacking(null); // Search for castle in scene
            }
        }
    }

    private void StartAttacking(BaseHealth target)
    {
        if (isAttacking) return;
        isAttacking = true;

        // Stop movement
        moveSpeed = 0;

        // If target not specified, find MainCastle
        if (target == null)
        {
            GameObject castle = GameObject.Find("MainCastle");
            if (castle != null) target = castle.GetComponent<BaseHealth>();
        }

        if (target != null)
        {
            StartCoroutine(AttackRoutine(target));
        }
    }

    private IEnumerator AttackRoutine(BaseHealth target)
    {
        if (anim != null)
        {
            anim.SetBool("isAttacking", true);
        }

        while (isAttacking)
        {
            if (anim != null)
            {
                anim.SetTrigger("AttackTrigger");
            }

            // Damage the castle
            if (target != null)
            {
                target.TakeDamage(1f);
            }

            // Wait for 1.5 seconds
            yield return new WaitForSeconds(1.5f);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check for collision with object tagged 'Base'
        if (other.CompareTag("Base") && !isAttacking)
        {
            BaseHealth baseHealth = other.GetComponent<BaseHealth>();
            StartAttacking(baseHealth);
        }
    }
}

