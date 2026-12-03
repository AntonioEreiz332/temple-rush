using UnityEngine;
using UnityEngine.SceneManagement;
using JUTPS.InteractionSystem.Interactables;

public class DoorLevelComplete : MonoBehaviour
{
    [Header("JU TPS Door")]
    public JUGeneralInteractable juDoor;

    [Header("Next Level")]
    public string nextLevelName;

    [Header("Interaction")]
    public float interactDistance = 3f;

    private bool locked = true;
    private bool playerNear = false;
    private GameObject player;
    private bool opening = false;

    public void SetLocked(bool value)
    {
        locked = value;

        if (locked)
        {
            Debug.Log("Door is LOCKED");
        }
        else
        {
            Debug.Log("Door is UNLOCKED - Press E");
        }
    }

    private void Update()
    {
        if (locked || opening)
            return;

        if (playerNear && player != null)
        {
            float distance = Vector3.Distance(
                player.transform.position,
                transform.position
            );

            if (distance <= interactDistance)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    OpenDoor();
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.gameObject;
            playerNear = true;

            Debug.Log("Player near door - Press E");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            player = null;
        }
    }

    private void OpenDoor()
    {
        opening = true;

        Debug.Log("DOOR OPENED!");

        // JU TPS door open
        if (juDoor != null)
        {
            juDoor.Interact();
        }

        // Unlock Level 2
        PlayerPrefs.SetInt("Level2Unlocked", 1);
        PlayerPrefs.Save();

        // Load next level
        Invoke(nameof(LoadNextLevel), 1f);
    }

    private void LoadNextLevel()
    {
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(nextLevelName))
        {
            SceneManager.LoadScene(nextLevelName);
        }
        else
        {
            // Load next scene by Build Index
            int nextScene =
                SceneManager.GetActiveScene().buildIndex + 1;

            SceneManager.LoadScene(nextScene);
        }
    }
}