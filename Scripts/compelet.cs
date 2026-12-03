using UnityEngine;

public class compelet : MonoBehaviour
{
    public string nextSceneName;

    private bool levelCompleted = false;

    private void OnTriggerEnter(Collider other)
    {
        if (levelCompleted || !other.CompareTag("Player"))
            return;

        levelCompleted = true;

        if (LevelCompleteManager.Instance != null)
        {
            LevelCompleteManager.Instance.CompleteLevel(nextSceneName);
        }
        else
        {
            Debug.LogError("LevelCompleteManager was not found in this scene.");
        }
    }
}