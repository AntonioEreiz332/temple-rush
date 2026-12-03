using UnityEngine;

public class DoorMarker : MonoBehaviour
{
    public Transform player;
    public Transform door;

    [Header("Marker")]
    public float height = 2.5f;
    public float rotateSpeed = 8f;

    private void Start()
    {
        if (player == null)
        {
            GameObject p =
                GameObject.FindGameObjectWithTag("Player");

            if (p != null)
                player = p.transform;
        }
    }

    private void Update()
    {
        if (player == null || door == null)
            return;

        // Marker player ke upar
        transform.position =
            player.position + Vector3.up * height;

        // Door ki direction
        Vector3 direction =
            door.position - player.position;

        direction.y = 0;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation =
                Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotateSpeed * Time.deltaTime
                );
        }
    }
}