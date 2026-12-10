using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Animator animator;

    public string horizontalAxis = "Horizontal";
    public string verticalAxis = "Vertical";
    public int punchMouseButton = 0;

    public string punchState = "Punch";
    public string walkingParameter = "IsWalking";
    public string punchTrigger = "Punch";

    private Rigidbody2D rb;
    private Health health;
    private AnimationHelper animationHelper;
    private FacingHelper facingHelper;
    private bool isPunching;
    private bool punchStarted;
    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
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

        if (punchMouseButton < 0 || punchMouseButton > 2)
        {
            Debug.LogWarning(name + ": punchMouseButton must be 0, 1 or 2. Setting it to 0 (left button).");
            punchMouseButton = 0;
        }
    }

    void Update()
    {
        if (animator == null || rb == null || animationHelper == null || facingHelper == null)
        {
            return;
        }

        if (health != null && health.IsDead())
        {
            StopMoving();
            return;
        }

        if (isPunching)
        {
            WaitForPunchToEnd();
            return;
        }

        if (Input.GetMouseButtonDown(punchMouseButton))
        {
            Punch();
            return;
        }

        ReadMovementInput();
    }

    void FixedUpdate()
    {
        if (rb == null || moveInput == Vector2.zero)
        {
            return;
        }

        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    private void ReadMovementInput()
    {
        float h = Input.GetAxis(horizontalAxis);
        float v = Input.GetAxis(verticalAxis);
        moveInput = new Vector2(h, v);

        if (h != 0 && v != 0)
        {
            moveInput = moveInput.normalized;
        }

        facingHelper.FaceDirection(h);

        animator.SetBool(walkingParameter, moveInput != Vector2.zero);
    }

    private void Punch()
    {
        isPunching = true;
        punchStarted = false;
        StopMoving();
        animator.SetTrigger(punchTrigger);
    }

    private void WaitForPunchToEnd()
    {
        if (animationHelper.IsPlaying(punchState))
        {
            punchStarted = true;
            return;
        }

        if (punchStarted)
        {
            isPunching = false;
            punchStarted = false;
        }
    }

    private void StopMoving()
    {
        moveInput = Vector2.zero;
        animator.SetBool(walkingParameter, false);
    }
}
