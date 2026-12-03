using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    [Header("Movement")]
    public float moveDistance = 3f;
    public float moveSpeed = 2f;

    [Header("Animation")]
    public float rotationSpeed = 120f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        // Smooth Left / Right movement
        float movement = Mathf.Sin(Time.time * moveSpeed) * moveDistance;

        transform.position =
            startPosition + Vector3.right * movement;

        // Rotation animation
        transform.Rotate(
            0f,
            rotationSpeed * Time.deltaTime,
            0f
        );
    }
}