using UnityEngine;
using JUTPS;

public class PlayerRespawn : MonoBehaviour
{
    public Transform respawnPoint;
    public float respawnDelay = 1f;

    private JUHealth health;
    private bool respawning = false;

    private void Start()
    {
        health = GetComponent<JUHealth>();

        if (health != null)
        {
            health.OnDeath.AddListener(OnPlayerDeath);
        }
    }

    private void OnPlayerDeath()
    {
        if (!respawning)
        {
            StartCoroutine(Respawn());
        }
    }

    private System.Collections.IEnumerator Respawn()
    {
        respawning = true;

        yield return new WaitForSeconds(respawnDelay);

        if (respawnPoint != null)
        {
            transform.position = respawnPoint.position;
            transform.rotation = respawnPoint.rotation;
        }

        // Health full
        health.ResetHealth();

        respawning = false;
    }
}