using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Player : MonoBehaviour
{
    Rigidbody2D rb;
    float moveInput;
    [SerializeField] float moveSpeed;
    float facingDirection = Vector2.right.x; // Default facing right

    [SerializeField] GameObject attackPoint;
    Collider2D hitBox;
    bool isAttacking = false; // Flag to prevent multiple attacks at the same time
    [SerializeField] float attackDuration = 0.1f;
    [SerializeField] float attackCooldown = 0.5f; // Cooldown time after an attack before the player can attack again
    [SerializeField] int damage = 1;
    [SerializeField] float moveForwardSpeed = 1f; // Speed at which the player moves forward during an attack

    [SerializeField] int maxHealth = 3;
    int health;
    SpriteRenderer spriteRenderer;
    [SerializeField] float flashDuration = 0.1f;
    [SerializeField] float knockbackDistance = 0.5f; // Distance the player is knocked back when hit
    [SerializeField] float deathAnimationDuration = 0.1f; // Duration of the death animation
    public bool isDead { get; private set; } = false; // Flag to indicate if the player is currently dead
    [SerializeField] float respawnDelay = 1f; // Delay before the player respawns after death
    [SerializeField] Transform respawnPoint; // Point where the player will respawn after death

    public static Player Instance { get; private set; }


    void Awake()
    {
        // Implement singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        rb = GetComponent<Rigidbody2D>();
        health = maxHealth; // Initialize health
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        hitBox = attackPoint.GetComponent<Collider2D>();
        UIManager.Instance.UpdatePlayerHealth(health, maxHealth); // Update the UI with the initial health
    }

    void Update()
    {
        if (isDead)
            return; // Skip input if the player is dead

        CheckMoveInput();
        if (Keyboard.current.fKey.wasPressedThisFrame && !isAttacking)
        {
            Attack();
        }
    }

    void FixedUpdate()
    {
        if (isDead)
            return; // Skip movement if the player is dead

        Move();
    }

    void CheckMoveInput()
    {
        moveInput = 0f;
        if (Keyboard.current.aKey.isPressed)
        {
            moveInput = -1f;
            // Flip the player to face left
            transform.localScale = new Vector3(Mathf.Sign(moveInput), 1, 1);
            facingDirection = -1f; // Update facing direction to left
        }
        if (Keyboard.current.dKey.isPressed)
        {
            moveInput = 1f;
            // Flip the player to face right
            transform.localScale = new Vector3(Mathf.Sign(moveInput), 1, 1);
            facingDirection = 1f; // Update facing direction to right
        }
    }

    void Move()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocityY);
    }

    void Attack()
    {
        isAttacking = true;
        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        StartCoroutine(EnableAndDisableHitboxRoutine());
        TriggerAttackAnim();
        
        // Wait for the attack animation to complete
        yield return new WaitForSeconds(attackCooldown);

        // Now allow attacks again
        isAttacking = false;
    }

    IEnumerator EnableAndDisableHitboxRoutine()
    {
        // 1. Enable
        hitBox.enabled = true;

        // 2. Wait
        yield return new WaitForSeconds(attackDuration);

        // 3. Disable
        hitBox.enabled = false;
    }

    void TriggerAttackAnim()
    {
        StartCoroutine(AttackStretchAnim());

        // Move the player forward in the direction they are facing
        transform.position = new Vector2(transform.position.x + facingDirection * moveForwardSpeed, transform.position.y);
    }

    IEnumerator AttackStretchAnim()
    {
        transform.localScale = new Vector3(1.2f * facingDirection, 0.8f, 1f); // Stretch the player
        yield return new WaitForSeconds(attackDuration);

        if(!isDead) // Only reset the scale if the player is not dead (to prevent conflicts with death animation)
            transform.localScale = new Vector3(1f * facingDirection, 1f, 1f); // Reset the player's scale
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
        transform.position = new Vector2(transform.position.x + attackDirection * knockbackDistance, transform.position.y);
    }

    IEnumerator ScaleToZeroThenRespawn()
    {
        Vector2 startScale = transform.localScale;
        float timeElapsed = 0f;

        while (timeElapsed < deathAnimationDuration)
        {
            timeElapsed += Time.deltaTime;
            float scaleProgress = timeElapsed / deathAnimationDuration;

            // Only scale the sprite, not the GameObject
            transform.localScale = Vector2.Lerp(startScale, Vector2.zero, scaleProgress);

            yield return null;
        }

        transform.localScale = Vector2.zero;

        yield return new WaitForSeconds(respawnDelay);

        // Respawn the player
        moveInput = 0f; // Reset move input to prevent unintended movement on respawn
        transform.position = respawnPoint.position;
        transform.localScale = Vector2.one;
        rb.bodyType = RigidbodyType2D.Dynamic; // Restore the player's Rigidbody2D to dynamic
        rb.linearVelocity = Vector2.zero; // Reset velocity to prevent unintended movement on respawn
        isDead = false; // Mark the player as alive again
        health = maxHealth;
        UIManager.Instance.UpdatePlayerHealth(health, maxHealth);
    }

    public void TakeDamage(int damage, float attackDirection)
    {
        if (health <= 0) return; // Prevent taking damage if already dead

        health -= damage;

        StartCoroutine(FlashRed());
        GetKnockedBack(attackDirection);

        UIManager.Instance.UpdatePlayerHealth(health, maxHealth);

        if (health <= 0f)
        {
            isDead = true;
            rb.linearVelocity = Vector2.zero; // Stop movement FIRST
            rb.bodyType = RigidbodyType2D.Kinematic; // Make the player kinematic to prevent physics interactions
            StartCoroutine(ScaleToZeroThenRespawn());
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage, facingDirection);
            }
        }
    }    
}
