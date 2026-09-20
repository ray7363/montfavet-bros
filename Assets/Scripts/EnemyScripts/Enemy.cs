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
    [SerializeField] protected float groundCheckRadius;
    [SerializeField] protected LayerMask groundLayer;

    [Header("Flip Settings")]
    [SerializeField] protected Vector2 flipBounceForce = new Vector2(2.5f, 3f);

    public int scoreToGive;
    protected bool canBeFlipped = true;
    protected bool DeathCoroutineExecuted;
    protected bool isFlipped;
    protected bool isDead;
    protected bool isGroundedLeft;
    protected bool isGroundedRight;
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

    protected virtual void Move()
    {
        rb.linearVelocity = new Vector2(moveDirection * speed, rb.linearVelocity.y);
    }

    public virtual void TryFlip()
    {
        if (canBeFlipped && !isFlipped && !isDead)
            Flip();
    }

    protected virtual void Flip()
    {
        isFlipped = true;

        Vector3 scale = transform.localScale;
        scale.y = -Mathf.Abs(scale.y);
        transform.localScale = scale;

        //bounce up and backwards when flipped
        rb.linearVelocity = new Vector2(-moveDirection * flipBounceForce.x, flipBounceForce.y);
    }

    protected virtual void SidewaysFlip()
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * moveDirection;
        transform.localScale = scale; //will be used in the future for when enemies bump into each other
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return; //ignore trigger colliders (like the player's flip circle), only react to solid colliders
        if (other.GetComponentInParent<PlayerMovementScript>() == null) return; //platforms can't kill this enemy, only the player can (fixes the flipped enemy dying when it lands back on a platform)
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
        rb.linearVelocity = new Vector2(-moveDirection * (flipBounceForce.x / 2), (flipBounceForce.y / 2));
        coll.enabled = false;
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
}
