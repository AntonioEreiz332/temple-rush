using UnityEngine;
using UnityEngine.SceneManagement;
using JUTPS;

public class SpikeDeath : MonoBehaviour
{
    public float restartDelay = 0.5f;

    private bool playerHit = false;

    private void OnTriggerEnter(Collider other)
    {
        if (playerHit)
            return;

        if (other.CompareTag("Player"))
        {
            playerHit = true;

            // Find JUHealth
            JUHealth health = other.GetComponentInParent<JUHealth>();

            // Kill Player
            if (health != null)
            {
                health.DoDamage(99999f);
            }

            // Restart Level
            Invoke(nameof(RestartLevel), restartDelay);
        }
    }

    private void RestartLevel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}