using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LevelCompleteManager : MonoBehaviour
{
    public static LevelCompleteManager Instance;

    [Header("Timer UI")]
    public TMP_Text timerText;

    [Header("Level Complete UI")]
    public GameObject levelCompletePanel;
    public TMP_Text finalTimeText;
    public Image[] starImages;

    [Header("Star Colors")]
    public Color earnedStarColor = new Color(1f, 0.72f, 0.05f, 1f);
    public Color unearnedStarColor = new Color(0.3f, 0.3f, 0.3f, 1f);

    [Header("Star Times (seconds)")]
    [Min(0f)] public float threeStarTime = 60f;
    [Min(0f)] public float twoStarTime = 90f;

    [Header("Scenes")]
    public string mainMenuSceneName = "MainMenu";

    private float elapsedTime = 0f;
    private bool levelCompleted = false;
    private string nextSceneName;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        levelCompleted = false;
        elapsedTime = 0f;

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }

        UpdateTimerText();
    }

    private void Update()
    {
        if (levelCompleted)
            return;

        elapsedTime += Time.deltaTime;
        UpdateTimerText();
    }

    public void CompleteLevel(string sceneToLoadNext)
    {
        if (levelCompleted)
            return;

        levelCompleted = true;
        nextSceneName = sceneToLoadNext;

        int earnedStars = CalculateStars();

        if (finalTimeText != null)
        {
            finalTimeText.text = "TIME: " + FormatTime(elapsedTime);
        }

        UpdateStarImages(earnedStars);

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void NextLevel()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            bool nextSceneIsMenu =
                nextSceneName == mainMenuSceneName;

            PrepareForSceneChange(nextSceneIsMenu);
            SceneManager.LoadScene(nextSceneName);
            return;
        }

        int nextSceneIndex =
            SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            PrepareForSceneChange(false);
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            PrepareForSceneChange(true);
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    public void RestartLevel()
    {
        PrepareForSceneChange(false);

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void MainMenu()
    {
        PrepareForSceneChange(true);
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private int CalculateStars()
    {
        if (elapsedTime <= threeStarTime)
            return 3;

        if (elapsedTime <= twoStarTime)
            return 2;

        return 1;
    }

    private void UpdateTimerText()
    {
        if (timerText != null)
        {
            timerText.text = "TIME: " + FormatTime(elapsedTime);
        }
    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        int hundredths = Mathf.FloorToInt(
            (timeInSeconds * 100f) % 100f
        );

        return string.Format(
            "{0:00}:{1:00}.{2:00}",
            minutes,
            seconds,
            hundredths
        );
    }

    private void UpdateStarImages(int numberOfStars)
    {
        if (starImages == null)
            return;

        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] == null)
                continue;

            starImages[i].color = i < numberOfStars
                ? earnedStarColor
                : unearnedStarColor;
        }
    }

    private void PrepareForSceneChange(bool showCursor)
    {
        Time.timeScale = 1f;
        Cursor.visible = showCursor;
        Cursor.lockState = showCursor
            ? CursorLockMode.None
            : CursorLockMode.Locked;
    }
}
