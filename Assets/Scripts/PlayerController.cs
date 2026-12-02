using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Animator animator;
    public string walkState = "Walk";
    public string idleState = "Idle";
    public string punchState = "Punch";

    private Rigidbody2D rb;
    private Health health;
    private bool isPunching;
    private float moveDirection;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();

        if (animator == null)
        {
            Debug.LogError(name + ": Animator is not assigned.");
        }

        if (health == null)
        {
            Debug.LogError(name + ": Health component is missing.");
        }

        if (rb == null)
        {
            Debug.LogError(name + ": Rigidbody2D component is missing.");
        }

        if (moveSpeed < 0)
        {
            Debug.LogWarning(name + ": moveSpeed can't be negative. Setting it to 5.");
            moveSpeed = 5f;
        }
    }

    void Update()
    {
        if (animator == null || rb == null)
        {
            return;
        }

        if (health != null && health.IsDead())
        {
            StopMoving();
            animator.Play(idleState);
            return;
        }

        if (isPunching)
        {
            if (!AnimationHelper.IsAnimationFinished(animator, punchState))
            {
                return;
            }
            isPunching = false;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Punch();
            return;
        }

        ReadMovementInput();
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

    private void ReadMovementInput()
    {
        moveDirection = Input.GetAxis("Horizontal");

        if (moveDirection != 0)
        {
            FaceDirection(moveDirection);
            animator.Play(walkState);
        }
        else
        {
            animator.Play(idleState);
        }
    }

    private void Punch()
    {
        isPunching = true;
        StopMoving();
        animator.Play(punchState, 0, 0f);
    }

    private void StopMoving()
    {
        moveDirection = 0f;
    }

    private void FaceDirection(float direction)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction);
        transform.localScale = scale;
    }
}
