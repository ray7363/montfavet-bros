using System.Collections;
using UnityEngine;

public class PlayerMovementScript : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float maxSpeed = 12f;
    [SerializeField] private float acceleration = 45f;

    [Header("Jump Settings")]
    [SerializeField] private float jumpVelocity = 15f;
    [SerializeField] private float gravityWhileRising = 4f;
    [SerializeField] private float gravityWhileFalling = 6f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;

    [Header("Ground Check Settings")]
    [SerializeField] private Transform groundCheckLeft;
    [SerializeField] private Transform groundCheckRight;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Ceiling Bonk Settings")]
    [SerializeField] private float ceilingStunDuration = 0.1f;
    [SerializeField] private float ceilingNudgeSpeed = 2.5f;

    [Header("Enemy Flip Settings")]
    [SerializeField] private CircleCollider2D flipTrigger;
    [SerializeField] private float flipTriggerDuration = 0.1f;

    /* [Header("Bounce Settings")]
    [SerializeField] private float horizontalBounceMultiplier;
    [SerializeField] private float verticalBounceMultiplier;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip jumpSound;

    [Header("Particle Effects")]
    [SerializeField] private ParticleSystem dustParticles;

    [Header("Is this player 2?")]
    [SerializeField] private bool isPlayerTwo;
    */

    private bool isGrounded;
    private bool isGroundedLeft;
    private bool isGroundedRight;
    private bool isJumping;
    private bool isCeilingStunned;
    private float ceilingStunTimer;
    private bool ceilingDriftActive;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private float flipTriggerTimer;
    private Rigidbody2D rb;
    private int facingDirection = 1;
    private Vector2 previousVelocity;
    private bool hasStopped;
    [SerializeField] private Animator animator;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        flipTrigger.enabled = false;
    }

    private void Update()
    {
        GroundCheck();
        HandleJumpInput();
        HandleFlip();
        UpdateAnimator();
        UpdateFlipTrigger();
        if (hasStopped) StartCoroutine(HaltCoroutine());
    }

    private void UpdateFlipTrigger()
    {
        if (flipTriggerTimer <= 0f)
            return;

        flipTriggerTimer -= Time.deltaTime;
        if (flipTriggerTimer <= 0f)
        {
            flipTrigger.enabled = false;
        }
    }

    private void FixedUpdate()
    {
        if (isCeilingStunned)
        {
            float driftSpeed = ceilingDriftActive ? facingDirection * ceilingNudgeSpeed : 0f;
            rb.linearVelocity = new Vector2(driftSpeed, 0f);

            ceilingStunTimer -= Time.fixedDeltaTime;
            if (ceilingStunTimer <= 0f)
            {
                isCeilingStunned = false;
            }
        }

        float input = /* isPlayerTwo ? Input.GetAxisRaw("HorizontalP2") : */Input.GetAxisRaw("Horizontal");
        hasStopped = Input.GetButtonUp("Horizontal");
        MovePlayer(input);
        ApplyGravity();
        previousVelocity = rb.linearVelocity;
    }

    private void GroundCheck()
    {
        isGroundedLeft = Physics2D.OverlapCircle(groundCheckLeft.position, groundCheckRadius, groundLayer);
        isGroundedRight = Physics2D.OverlapCircle(groundCheckRight.position, groundCheckRadius, groundLayer);

        isGrounded = (isGroundedLeft || isGroundedRight) && Mathf.Abs(rb.linearVelocity.y) <= 0.01f;

        if (isGrounded)
        {
            isJumping = false;
            coyoteTimer = coyoteTime;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }
    }

    private void HandleJumpInput()
    {
        if (/*isPlayerTwo ? Input.GetButtonDown("JumpP2") : */Input.GetButtonDown("Jump"))
            jumpBufferTimer = jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        if (jumpBufferTimer > 0f && coyoteTimer > 0f && rb.linearVelocity.y <= 0.01f)
        {
            isJumping = true;
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
            // SoundFXManager.instance.PlaySound(jumpSound, transform);
            // dustParticles.Play();

            float input = /* isPlayerTwo ? Input.GetAxisRaw("HorizontalP2") : */Input.GetAxisRaw("Horizontal");
            float jumpXVelocity = input != 0f ? input * maxSpeed : rb.linearVelocity.x;
            rb.linearVelocity = new Vector2(jumpXVelocity, jumpVelocity);

            //face the direction you're jumping towards, since HandleFlip only runs while grounded
            if (input != 0f && (int)Mathf.Sign(input) != facingDirection)
            {
                Flip();
                facingDirection = (int)Mathf.Sign(input);
            }
        }
    }

    private void HandleFlip()
    {
        if (!isGrounded)
            return;

        float input = Input.GetAxisRaw("Horizontal");
        if (input != 0f && Mathf.Sign(input) != facingDirection)
        {
            Flip();
            animator.Play("Stop");
            facingDirection = (int)Mathf.Sign(input);
        }
    }

    private void UpdateAnimator()
    {
        if (animator != null)
        {
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool("IsRunning", Mathf.Abs(rb.linearVelocity.x) > 0.01f);
            animator.SetFloat("Speed", rb.linearVelocity.x);
        }
        else
        {
            Debug.Log("no animator");
        }
    }

    private void MovePlayer(float input)
    {
        if (!isGrounded)
            return;
        float targetSpeed = input * maxSpeed;
        float newXVelocity = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, acceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newXVelocity, rb.linearVelocity.y);
    }

    private void ApplyGravity()
    {
        if (isCeilingStunned)
            return;

        rb.gravityScale = rb.linearVelocity.y > 0f ? gravityWhileRising : gravityWhileFalling;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!flipTrigger.enabled || !flipTrigger.IsTouching(other))
            return;

        if (other.TryGetComponent(out Enemy enemy))
        {
            enemy.TryFlip();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y < -0.5f)
            {
                HandleCeilingHit(collision);
                return;
            }
        }
    }

    private void HandleCeilingHit(Collision2D collision)
    {
        TriggerCeilingBump(collision);

        flipTrigger.enabled = true;
        flipTriggerTimer = flipTriggerDuration;

        isCeilingStunned = true;
        ceilingStunTimer = ceilingStunDuration;
        ceilingDriftActive = Mathf.Abs(rb.linearVelocity.x) > 1f;
        float driftSpeed = ceilingDriftActive ? facingDirection * ceilingNudgeSpeed : 0f;
        rb.linearVelocity = new Vector2(driftSpeed, 0f);
        rb.gravityScale = 0f;
        isJumping = false;
    }

    private void TriggerCeilingBump(Collision2D collision)
    {
        Renderer platformRenderer = collision.collider.GetComponentInParent<Renderer>();
        if (platformRenderer == null)
            return;
        Material mat = platformRenderer.material;
        // Debug.Log("Bump should be triggered now")
        mat.SetFloat("_Center", collision.GetContact(0).point.x);
        mat.SetFloat("_StartTime", Time.time); //it took me 6 FUCKING HOURS to get this working. do NOT touch this.
    }

    private IEnumerator HaltCoroutine()
    {
        animator.SetTrigger("HasStopped");
        yield return new WaitForSecondsRealtime(0.5f);
        hasStopped = false;
    }

    private void Flip()
    {
        /*if (isGrounded)
        {
            dustParticles.Play();
            }*/

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    /*private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isGrounded)
        {
            Vector2 hitDirection = collision.GetContact(0).normal; // direction pointing away from the surface that was hit

            if (Mathf.Abs(hitDirection.x) > Mathf.Abs(hitDirection.y)) // bounce when hitting the side of a platform
            {
                rb.linearVelocity = new Vector2(0f, previousVelocity.y);
                var horizontalBouncePower = maxSpeed * horizontalBounceMultiplier;
                rb.AddForce(new Vector2(hitDirection.x * horizontalBouncePower, 0f), ForceMode2D.Impulse);
            }
            else if (hitDirection.y < -0.5f && collision.gameObject.CompareTag("Ceiling")) // bounce when hitting the bottom of the ceiling
            {
                rb.linearVelocity = new Vector2(previousVelocity.x, 0f);
                var verticalBouncePower = jumpPower * verticalBounceMultiplier;
                rb.AddForce(new Vector2(0f, -verticalBouncePower), ForceMode2D.Impulse);
            }
        }
    }*/
}
