using UnityEngine;

public class EnemyRespawnScript : MonoBehaviour
{
    public float leftConstraint = -6.4f;
    public float rightConstraint = 6.4f;
    public float downConstraint = -2.5f;
    public float respawnPositionUp = 3.5f;

    private void Update()
    {
        Vector2 newPosition = transform.position;

        if (transform.position.x < leftConstraint && transform.position.y <= downConstraint)
        {
            newPosition.y = respawnPositionUp;
        }
        else if (transform.position.x > rightConstraint && transform.position.y <= downConstraint)
        {
            newPosition.y = respawnPositionUp;
        }
        
        transform.position = new Vector2(newPosition.x, newPosition.y);
    }
}
