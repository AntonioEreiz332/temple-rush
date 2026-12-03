using UnityEngine;
using UnityEngine.SceneManagement;

public class Mouse1 : MonoBehaviour
{
    void Start()
    {
        CheckCursor();
    }

    void CheckCursor()
    {
        if (SceneManager.GetActiveScene().name == "Main Menu")
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}