using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static int deathCount = 0; // Static variable to track the total number of enemies killed across all instances  

    [SerializeField] int health = 5;
    SpriteRenderer spriteRenderer;
    Rigidbody2D rb;
    [SerializeField] float flashDuration = 0.1f;
    [SerializeField] float knockbackDistance = 1f; // Distance the enemy is knocked back when hit
    [SerializeField] float deathAnimationDuration = 0.1f; // Duration of the death animation
    bool isDead = false; // Flag to indicate if the enemy is currently dead

    [SerializeField] float moveSpeed = 1f; // Speed at which the enemy moves towards the player
    [SerializeField] float detectionRange = 5f; // Range within which the enemy detects the player

    [SerializeField] int damage = 1; // Damage the enemy deals to the player
    Vector2 currentMovingDirection = Vector2.zero; // Current direction the enemy is moving towards (used for knockback)

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        UIManager.Instance.UpdateKillCount(deathCount); // Update the UI with the initial kill count
    }

    void Update()
    {
        if(isDead || Player.Instance.isDead) return; // Skip movement if the enemy is dead or the player is dead

        MoveTowardsPlayer();
    }

    void MoveTowardsPlayer()
    {
        if (Player.Instance == null) return; // Ensure player exists
        float distanceToPlayer = Vector2.Distance(transform.position, Player.Instance.transform.position);

        if (distanceToPlayer <= detectionRange)
        {
            currentMovingDirection = (Player.Instance.transform.position - transform.position).normalized;
            transform.position = Vector2.MoveTowards(transform.position, Player.Instance.transform.position, moveSpeed * Time.deltaTime);
        }
    }

    IEnumerator FlashRed()
    {
        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
    }

    void GetKnockedBack(float attackDirection)
    {       
        rb.linearVelocity = new Vector2(attackDirection * knockbackDistance, rb.linearVelocityY);
    }

    public void TakeDamage(int damage, float attackDirection)
    {
        if (health <= 0) return; // Prevent taking damage if already dead

        health -= damage;
        StartCoroutine(FlashRed());
        GetKnockedBack(attackDirection);
        if (health <= 0f)
        {
            StartCoroutine(ScaleToZeroThenDie());
        }
    }

    IEnumerator ScaleToZeroThenDie()
    {
        Vector2 startScale = transform.localScale;
        float timeElapsed = 0f;

        while (timeElapsed < deathAnimationDuration)
        {
            // Calculate progress (from 0 to 1)
            timeElapsed += Time.deltaTime;
            float scaleProgress = timeElapsed / deathAnimationDuration;

            // Interpolate the scale
            transform.localScale = Vector2.Lerp(startScale, Vector2.zero, scaleProgress);

            // Wait until the next frame
            yield return null;
        }

        // Ensure scale is exactly zero and destroy the GameObject
        transform.localScale = Vector2.zero;
        Die();
    }

    void Die()
    {
        SpawnInstance.currentEnemyCount--;
        isDead = true; // Set the enemy as dead to prevent further interactions
        deathCount++; // Increment the kill count when the enemy dies
        UIManager.Instance.UpdateKillCount(deathCount); // Update the UI with the new kill count
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player.Instance.TakeDamage(damage, currentMovingDirection.x);
            TakeDamage(health, -currentMovingDirection.x); // Instantly kill the enemy after damaging the player
        }
    }
}
