using UnityEngine;
using UnityEngine.SceneManagement;

public class MouseCursorManager : MonoBehaviour
{
    void Start()
    {
        CheckCursor();
    }

    void CheckCursor()
    {
        if (SceneManager.GetActiveScene().name == "Victory")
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