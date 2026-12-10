using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public int damage = 30;
    public float attackCooldown = 2f;
    public float moveSpeed = 2f;
    public Animator animator;
    public string playerTag = "Player";
    public Health playerHealth;

    public string punchState = "Punch";
    public string hurtState = "Hurt";
    public string dieState = "Die";
    public string walkingParameter = "IsWalking";
    public string punchingParameter = "IsPunching";
    public string hurtTrigger = "Hurt";
    public string dieTrigger = "Die";

    public bool blinkOnDeath = true;
    public float blinkDuration = 1f;
    public float blinkInterval = 0.1f;

    private Rigidbody2D rb;
    private Health health;
    private bool deathHandled;
    private bool isHurt;
    private bool playerInRange;
    private int lastHealth;
    private Vector2 moveDirection;
    private Coroutine hurtCoroutine;
    private Coroutine attackCoroutine;
    private SpriteRenderer spriteRenderer;
    private AnimationHelper animationHelper;
    private FacingHelper facingHelper;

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
        spriteRenderer = GetComponent<SpriteRenderer>();
        animationHelper = GetComponent<AnimationHelper>();
        facingHelper = GetComponent<FacingHelper>();

        if (animationHelper == null)
        {
            Debug.LogError(name + ": AnimationHelper component is missing.");
        }

        if (facingHelper == null)
        {
            Debug.LogError(name + ": FacingHelper component is missing.");
        }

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
        
        if (blinkOnDeath && spriteRenderer == null)
        {
            Debug.LogWarning(name + ": SpriteRenderer component is missing. Blinking won't be visible.");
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
        if (animator == null || rb == null || health == null || animationHelper == null || facingHelper == null)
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
            
            if (animationHelper.IsPlaying(punchState))
            {
                StopMoving();
                return;
            }

            ChasePlayer();
        }
    }

    void FixedUpdate()
    {
        if (rb == null || moveDirection == Vector2.zero)
        {
            return;
        }

        rb.MovePosition(rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime);
    }

    private IEnumerator AttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackCooldown);

            animator.SetBool(punchingParameter, true);

            while (!animationHelper.IsPlaying(punchState))
            {
                yield return null;
            }

            animator.SetBool(punchingParameter, false);

            while (animationHelper.IsPlaying(punchState))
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

        while (!animationHelper.IsPlaying(hurtState))
        {
            yield return null;
        }

        while (animationHelper.IsPlaying(hurtState))
        {
            yield return null;
        }

        isHurt = false;
        hurtCoroutine = null;
    }
    
    private IEnumerator DeathBlinkRoutine()
    {
        yield return null;

        while (!animationHelper.IsAnimationFinished(dieState))
        {
            yield return null;
        }

        float elapsed = 0f;
        bool visible = true;

        while (elapsed < blinkDuration)
        {
            visible = !visible;
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = visible;
            }
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        gameObject.SetActive(false);
    }

    private void StopAttacking()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        animator.SetBool(punchingParameter, false);
    }

    private void GetHurt()
    {
        StopAttacking();
        StopMoving();

        if (hurtCoroutine != null)
        {
            StopCoroutine(hurtCoroutine);
        }

        if (!animationHelper.IsPlaying(hurtState))
        {
            animator.SetTrigger(hurtTrigger);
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
        animator.SetBool(punchingParameter, false);
        animator.SetTrigger(dieTrigger);
        
        if (blinkOnDeath)
        {
            StartCoroutine(DeathBlinkRoutine());
        }
    }

    private void ChasePlayer()
    {
        Vector2 toPlayer = playerHealth.transform.position - transform.position;
        moveDirection = toPlayer.normalized;
        animator.SetBool(walkingParameter, true);
    }

    private void StopMoving()
    {
        moveDirection = Vector2.zero;
        animator.SetBool(walkingParameter, false);
    }

    private void FacePlayer()
    {
        float difference = playerHealth.transform.position.x - transform.position.x;
        facingHelper.FaceDirection(difference);
    }
}
