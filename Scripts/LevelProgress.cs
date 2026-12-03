using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelProgress : MonoBehaviour
{
    public static LevelProgress Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CompleteLevel(int completedLevel)
    {
        int nextLevel = completedLevel + 1;

        // Unlock next level
        if (nextLevel <= 3)
        {
            PlayerPrefs.SetInt("Level" + nextLevel, 1);

            // Save player's latest level
            PlayerPrefs.SetInt("LastLevel", nextLevel);

            PlayerPrefs.Save();
        }
    }

    public void ContinueGame()
    {
        int lastLevel = PlayerPrefs.GetInt("LastLevel", 1);

        if (lastLevel > 3)
            lastLevel = 3;

        SceneManager.LoadScene("Level" + lastLevel);
    }
}