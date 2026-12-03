using UnityEngine;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    public SceneFader fader;

    public Button level2Button;
    public Button level3Button;

    void Start()
    {
        level2Button.interactable = PlayerPrefs.GetInt("Level2Unlocked", 0) == 1;
        level3Button.interactable = PlayerPrefs.GetInt("Level3Unlocked", 0) == 1;
    }

    public void Level1()
    {
        fader.FadeTo("Level1");
    }

    public void Level2()
    {
        if (PlayerPrefs.GetInt("Level2Unlocked", 0) == 1)
            fader.FadeTo("Level2");
    }

    public void Level3()
    {
        if (PlayerPrefs.GetInt("Level3Unlocked", 0) == 1)
            fader.FadeTo("Level3");
    }

    // Use this ONCE to reset all progress
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey("Level2Unlocked");
        PlayerPrefs.DeleteKey("Level3Unlocked");
        PlayerPrefs.DeleteKey("LastLevel");

        PlayerPrefs.Save();

        level2Button.interactable = false;
        level3Button.interactable = false;
    }
}