using UnityEngine;

public class SideStepper : Enemy
{
    private bool flippedOnce = false;

    protected override void Flip()
    {        
        isFlipped = !isFlipped;
        timeToFlip = flipCooldown;

        if (!isFlipped && !flippedOnce)
        {
            rb.linearVelocity = new Vector2(-moveDirection * flipBounceForce.x, flipBounceForce.y);
            flippedOnce = true;
            return;
        }
        if (isFlipped && flippedOnce)
        {
            rb.linearVelocity = new Vector2(-moveDirection * flipBounceForce.x, flipBounceForce.y);
            flippedOnce = false;        
            Vector3 scale = transform.localScale;
            scale.y = -Mathf.Abs(scale.y);
            transform.localScale = scale;
        }
        if (!isFlipped && flippedOnce)
        {
            rb.linearVelocity = new Vector2(0f, flipBounceForce.y);
            Vector3 scale = transform.localScale;
            scale.y = Mathf.Abs(scale.y);
            transform.localScale = scale;
        }
        
        /*Vector3 scale = transform.localScale;
        scale.y = isFlipped ? -Mathf.Abs(scale.y) : Mathf.Abs(scale.y);
        transform.localScale = scale;*/
    }
}
