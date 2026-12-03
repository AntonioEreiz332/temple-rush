using UnityEngine;
using UnityEngine.SceneManagement;

public class endgame : MonoBehaviour
{
    public void GameEnd()
    {
        SceneManager.LoadScene(0);

    }

    public void Quitthegame()
    {
        Application.Quit();
    }

}



