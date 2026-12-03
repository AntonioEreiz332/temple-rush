using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelComplete : MonoBehaviour
{
    public int levelNumber;

    private bool completed = false;

    private void OnTriggerEnter(Collider other)
    {
        if (completed)
            return;

        if (!other.CompareTag("Player"))
            return;

        completed = true;

        if (levelNumber == 1)
        {
            PlayerPrefs.SetInt("Level2Unlocked", 1);
            PlayerPrefs.SetInt("LastLevel", 2);
            PlayerPrefs.Save();

            SceneManager.LoadScene("Level2");
        }
        else if (levelNumber == 2)
        {
            PlayerPrefs.SetInt("Level3Unlocked", 1);
            PlayerPrefs.SetInt("LastLevel", 3);
            PlayerPrefs.Save();

            SceneManager.LoadScene("Level3");
        }
        else if (levelNumber == 3)
        {
            Debug.Log("ALL LEVELS COMPLETED!");
        }
    }
}