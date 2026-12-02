using System.Collections;
using UnityEngine;
using UnityEngine.PlayerLoop;

public abstract class Enemy : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] protected float speed = 1;
    [SerializeField] protected float jumpForce;

    [Header("Ground Check Settings")]
    [SerializeField] protected Transform groundCheckLeft;
    [SerializeField] protected Transform groundCheckRight;
    [SerializeField] protected Transform flippedGroundCheckLeft;
    [SerializeField] protected Transform flippedGroundCheckRight;
    [SerializeField] protected float groundCheckRadius = 0.2f;
    [SerializeField] protected LayerMask groundLayer;

    [Header("Flip Settings")]
    [SerializeField] protected Vector2 flipBounceForce = new (1f, 3f);
    [SerializeField] protected float flipCooldown = 0.25f;

    public int scoreToGive;
    
    protected float bottomConstraint = -2.8f;
    protected float topConstraint = 3.5f;
    protected float rightConstraint = 6.4f;
    protected float leftConstraint = -6.4f;
    protected float timeToFlip = 0.25f;
    protected bool canBeFlipped = true;
    protected bool DeathCoroutineExecuted;
    protected bool isFlipped;
    protected bool isDead;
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
        Warp();
        if (!DeathCoroutineExecuted && isDead)
        {
            StartCoroutine(DeathCoroutine());
        }
        timeToFlip -= Time.deltaTime;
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

    protected virtual void Warp()
    {
        Vector3 newPosition = transform.position;

        if (transform.position.y < bottomConstraint && (transform.position.x > rightConstraint ||  transform.position.x < leftConstraint))
        {
            newPosition.y = topConstraint;
        }
        transform.position = newPosition;   
    }
    
    protected virtual void Move()
    {
        rb.linearVelocity = new Vector2(moveDirection * speed, rb.linearVelocity.y);
    }

    public virtual void TryFlip()
    {
        if (canBeFlipped && isGrounded && !isDead && timeToFlip <= 0)
            Flip();
    }

    protected virtual void Flip()
    {
        isFlipped = !isFlipped;
        
        timeToFlip = flipCooldown;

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
