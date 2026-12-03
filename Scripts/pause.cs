using UnityEngine;
using UnityEngine.SceneManagement;

public class pause : MonoBehaviour
{
    public void gotomenu()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("Main Menu");
    }
}
