using UnityEngine;

public class SwingingTrap : MonoBehaviour
{
    [Header("Swing Settings")]
    [Range(0f, 90f)]
    public float maxAngle = 60f;

    [Min(0f)]
    public float speed = 1.8f;

    public Vector3 rotationAxis = Vector3.forward;

    [Tooltip("Use a different value on copied traps so they do not all swing together.")]
    public float startOffset = 0f;

    private Quaternion startingRotation;

    private void Start()
    {
        startingRotation = transform.localRotation;
    }

    private void Update()
    {
        Vector3 axis = rotationAxis.sqrMagnitude > 0f
            ? rotationAxis.normalized
            : Vector3.forward;

        float angle = Mathf.Sin(
            (Time.time + startOffset) * speed
        ) * maxAngle;

        transform.localRotation =
            startingRotation *
            Quaternion.AngleAxis(angle, axis);
    }
}
