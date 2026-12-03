using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public Transform respawnPoint;
    public AudioClip deathSound;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("DeathBox"))
        {
            Die();
        }
    }

    private void Die()
    {
        // Death sound
        if (deathSound != null)
        {
            if (audioSource != null)
            {
                audioSource.PlayOneShot(deathSound);
            }
            else
            {
                AudioSource.PlayClipAtPoint(deathSound, transform.position);
            }
        }

        // Respawn
        if (respawnPoint != null)
        {
            transform.position = respawnPoint.position;
            transform.rotation = respawnPoint.rotation;
        }
        else
        {
            Debug.LogWarning("Respawn Point assign nahi kiya!");
        }
    }
}