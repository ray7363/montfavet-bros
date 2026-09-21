using System.Collections;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] protected float speed;
    [SerializeField] protected float jumpForce;

    [Header("Ground Check Settings")]
    [SerializeField] protected Transform groundCheckLeft;
    [SerializeField] protected Transform groundCheckRight;
    [SerializeField] protected Transform flippedGroundCheckLeft;
    [SerializeField] protected Transform flippedGroundCheckRight;
    [SerializeField] protected float groundCheckRadius;
    [SerializeField] protected LayerMask groundLayer;

    [Header("Flip Settings")]
    [SerializeField] protected Vector2 flipBounceForce = new Vector2(2.5f, 3f);
    [SerializeField] protected float flipCooldown = 0.25f;

    public int scoreToGive;
    protected bool canBeFlipped = true;
    protected bool DeathCoroutineExecuted;
    protected bool isFlipped;
    protected bool isDead;
    protected float lastFlipTime = -Mathf.Infinity;
    protected bool isGroundedLeft;
    protected bool isGroundedRight;
    protected bool fIsGroundedLeft;
    protected bool fIsGroundedRight;
    protected bool isGrounded;
    protected float moveDirection = 1f;
    protected Rigidbody2D rb;
    protected Animator anim;
    protected BoxCollider2D coll;


    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        coll = GetComponent<BoxCollider2D>();
    }

    protected virtual void Update()
    {
        GroundCheck();
        if (!DeathCoroutineExecuted && isDead)
        {
            StartCoroutine(DeathCoroutine());
        }
    }

    protected virtual void FixedUpdate()
    {
        if (!isDead && !isFlipped)
            Move();
    }

    protected virtual void GroundCheck()
    {
        if (!isFlipped)
        {
            isGroundedLeft = Physics2D.OverlapCircle(groundCheckLeft.position, groundCheckRadius, groundLayer);
            isGroundedRight = Physics2D.OverlapCircle(groundCheckRight.position, groundCheckRadius, groundLayer);
            isGrounded = (isGroundedLeft || isGroundedRight) && Mathf.Abs(rb.linearVelocity.y) <= 0.01f;
        }
        else
        {
            fIsGroundedLeft = Physics2D.OverlapCircle(flippedGroundCheckLeft.position, groundCheckRadius, groundLayer);
            fIsGroundedRight = Physics2D.OverlapCircle(flippedGroundCheckRight.position, groundCheckRadius, groundLayer);
            isGrounded = (fIsGroundedLeft || fIsGroundedRight) && Mathf.Abs(rb.linearVelocity.y) <= 0.01f;
        }
    }

    protected virtual void Move()
    {
        rb.linearVelocity = new Vector2(moveDirection * speed, rb.linearVelocity.y);
    }

    public virtual void TryFlip()
    {
        if (canBeFlipped && isGrounded && !isDead && Time.time >= lastFlipTime + flipCooldown)
            Flip();
    }

    protected virtual void Flip()
    {
        isFlipped = !isFlipped;
        lastFlipTime = Time.time;

        if (isFlipped)
        {
            rb.linearVelocity = new Vector2(-moveDirection * flipBounceForce.x, flipBounceForce.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, flipBounceForce.y);
        }
        Vector3 scale = transform.localScale;
        scale.y = isFlipped ? -Mathf.Abs(scale.y) : Mathf.Abs(scale.y);
        transform.localScale = scale;
    }

    protected virtual void SidewaysFlip()
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * moveDirection;
        transform.localScale = scale; //will be used in the future for when enemies bump into each other
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;
        if (other.GetComponentInParent<PlayerMovementScript>() == null) return;
        if (!isFlipped) return; //will add behavior so that the player dies when colliding with the enemy
        else
        {
            isDead = true;
            StartCoroutine(DeathCoroutine());
        }
    }

    protected virtual IEnumerator DeathCoroutine()
    {
        DeathCoroutineExecuted = true;
        rb.linearVelocity = new Vector2(-moveDirection * (flipBounceForce.x / 2f), flipBounceForce.y / 1.5f);
        rb.gravityScale = 2;
        foreach (Collider2D collider in GetComponents<Collider2D>())
            collider.enabled = false;
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
}
