using UnityEngine;
using JUTPS;

public class DeathBox : MonoBehaviour
{
    public float damage = 9999f;

    private void OnTriggerEnter(Collider other)
    {
        JUHealth health = other.GetComponentInParent<JUHealth>();

        if (health != null)
        {
            health.DoDamage(damage);
        }
    }
}