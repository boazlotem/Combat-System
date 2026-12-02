using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public int damage = 30;
    public float attackCooldown = 2f;
    public float moveSpeed = 2f;
    public Animator animator;
    public string walkState = "Walk";
    public string idleState = "Idle";
    public string punchState = "Punch";
    public string hurtState = "Hurt";
    public string dieState = "Die";
    public string playerTag = "Player";
    public Health playerHealth;

    // בונוס
    public bool blinkOnDeath = true;
    public float blinkDuration = 1f;
    public float blinkInterval = 0.1f;

    private Rigidbody2D rb;
    private Health health;
    private bool deathHandled;
    private bool isHurt;
    private bool playerInRange;
    private int lastHealth;
    private float moveDirection;
    private Coroutine hurtCoroutine;
    private Coroutine attackCoroutine;

    public void SetTarget(Health target)
    {
        if (target == null)
        {
            Debug.LogError(name + ": SetTarget received a null target.");
            return;
        }

        playerHealth = target;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();

        if (animator == null)
        {
            Debug.LogError(name + ": Animator is not assigned.");
        }

        if (rb == null)
        {
            Debug.LogError(name + ": Rigidbody2D component is missing.");
        }

        if (health == null)
        {
            Debug.LogError(name + ": Health component is missing.");
        }

        if (damage <= 0)
        {
            Debug.LogWarning(name + ": damage must be positive. Setting it to 30.");
            damage = 30;
        }

        if (attackCooldown < 0)
        {
            Debug.LogWarning(name + ": attackCooldown can't be negative. Setting it to 2.");
            attackCooldown = 2f;
        }

        if (moveSpeed < 0)
        {
            Debug.LogWarning(name + ": moveSpeed can't be negative. Setting it to 2.");
            moveSpeed = 2f;
        }

        // בונוס
        if (blinkOnDeath && !HasChildSprites())
        {
            Debug.LogWarning(name + ": no child has a SpriteRenderer. Blinking won't be visible.");
        }

        if (blinkDuration <= 0)
        {
            Debug.LogWarning(name + ": blinkDuration must be positive. Setting it to 1.");
            blinkDuration = 1f;
        }

        if (blinkInterval <= 0)
        {
            Debug.LogWarning(name + ": blinkInterval must be positive. Setting it to 0.1.");
            blinkInterval = 0.1f;
        }
    }

    void Start()
    {
        if (health != null)
        {
            lastHealth = health.GetHealth();
        }

        if (playerHealth == null)
        {
            Debug.LogWarning(name + ": no target yet. Assign Player Health in the Inspector or call SetTarget.");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = false;
        }
    }

    void Update()
    {
        if (animator == null || rb == null || health == null)
        {
            return;
        }

        if (deathHandled)
        {
            return;
        }

        if (health.IsDead())
        {
            Die();
            return;
        }

        int currentHealth = health.GetHealth();
        if (currentHealth < lastHealth)
        {
            lastHealth = currentHealth;
            GetHurt();
            return;
        }

        if (isHurt)
        {
            return;
        }

        if (playerHealth == null || playerHealth.IsDead())
        {
            StopAttacking();
            StopMoving();
            animator.Play(idleState);
            return;
        }

        FacePlayer();

        if (playerInRange)
        {
            StopMoving();
            if (attackCoroutine == null)
            {
                attackCoroutine = StartCoroutine(AttackLoop());
            }
        }
        else
        {
            StopAttacking();
            ChasePlayer();
            animator.Play(walkState);
        }
    }

    void FixedUpdate()
    {
        if (rb == null || moveDirection == 0)
        {
            return;
        }

        Vector2 step = new Vector2(moveDirection * moveSpeed * Time.fixedDeltaTime, 0f);
        rb.MovePosition(rb.position + step);
    }

    private IEnumerator AttackLoop()
    {
        while (true)
        {
            animator.Play(idleState);
            yield return new WaitForSeconds(attackCooldown);

            animator.Play(punchState, 0, 0f);
            yield return null;

            while (!AnimationHelper.IsAnimationFinished(animator, punchState))
            {
                yield return null;
            }

            if (playerInRange && playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }

    private IEnumerator HurtRoutine()
    {
        isHurt = true;
        animator.Play(hurtState, 0, 0f);
        yield return null;

        while (!AnimationHelper.IsAnimationFinished(animator, hurtState))
        {
            yield return null;
        }

        isHurt = false;
        hurtCoroutine = null;
        animator.Play(idleState);
    }

    // בונוס
    private IEnumerator DeathBlinkRoutine()
    {
        yield return null;

        while (!AnimationHelper.IsAnimationFinished(animator, dieState))
        {
            yield return null;
        }

        float elapsed = 0f;
        bool visible = true;

        while (elapsed < blinkDuration)
        {
            visible = !visible;
            SetSpritesVisible(visible);
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        gameObject.SetActive(false);
    }

    // בונוס
    private void SetSpritesVisible(bool visible)
    {
        foreach (Transform child in transform)
        {
            SpriteRenderer spriteRenderer = child.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = visible;
            }
        }
    }

    // בונוס
    private bool HasChildSprites()
    {
        foreach (Transform child in transform)
        {
            if (child.GetComponent<SpriteRenderer>() != null)
            {
                return true;
            }
        }

        return false;
    }

    private void StopAttacking()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
    }

    private void GetHurt()
    {
        StopAttacking();
        StopMoving();

        if (hurtCoroutine != null)
        {
            StopCoroutine(hurtCoroutine);
        }

        hurtCoroutine = StartCoroutine(HurtRoutine());
    }

    private void Die()
    {
        deathHandled = true;
        StopAllCoroutines();
        attackCoroutine = null;
        hurtCoroutine = null;
        isHurt = false;

        StopMoving();
        animator.Play(dieState, 0, 0f);

        // בונוס
        if (blinkOnDeath)
        {
            StartCoroutine(DeathBlinkRoutine());
        }
    }

    private void ChasePlayer()
    {
        moveDirection = Mathf.Sign(playerHealth.transform.position.x - transform.position.x);
    }

    private void StopMoving()
    {
        moveDirection = 0f;
    }

    private void FacePlayer()
    {
        float difference = playerHealth.transform.position.x - transform.position.x;
        if (difference == 0)
        {
            return;
        }

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(difference);
        transform.localScale = scale;
    }
}
