using UnityEngine;

public class PlatformMove : MonoBehaviour
{
    public float moveDistance = 3f;
    public float speed = 2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.Sin(Time.time * speed) * moveDistance;

        transform.position = startPosition + Vector3.up * movement;
    }
}