using UnityEngine;

public class ScreenWrapScript : MonoBehaviour
{
    public float leftConstraint = -6.5f;
    public float rightConstraint = -6.5f;

    void Update()
    {
        Vector3 newPosition = transform.position;
        if (transform.position.x > rightConstraint)
        {
            newPosition.x = leftConstraint;
        }
        else if (transform.position.x < leftConstraint)
        {
            newPosition.x = rightConstraint;
        }
        transform.position = newPosition;
    }
}
