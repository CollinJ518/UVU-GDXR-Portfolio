using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // TextMeshPro, the text type your menu buttons already use

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player Settings")]
    public int maxLives = 2;
    private int currentLives;

    [Header("Timer")]
    private float survivalTime = 0f;
    private bool gameActive = true;
    private int lastShownTenths = -1; // so the timer text only changes when the number changes

    [Header("In-game UI (assign in Inspector)")]
    public TMP_Text livesText;
    public TMP_Text timerText;

    [Header("Game Over screen (assign in Inspector)")]
    public GameObject gameOverPanel;
    public TMP_Text finalTimeText;   // optional: shows "You lasted 23.4 seconds"
    public GameObject quitButton;    // hidden automatically in the web version

    void Awake()
    {
        // Simple singleton so other scripts can call GameManager.Instance
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        currentLives = maxLives;
        UpdateLivesText();
        UpdateTimerText();
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

#if UNITY_WEBGL && !UNITY_EDITOR
        // Application.Quit() does nothing in a browser, so hide the button there
        if (quitButton != null) quitButton.SetActive(false);
#endif
    }

    void Update()
    {
        if (!gameActive) return;

        survivalTime += Time.deltaTime;

        // Only rebuild the timer text when the displayed tenth of a second changes
        int tenths = (int)(survivalTime * 10f);
        if (tenths != lastShownTenths)
        {
            lastShownTenths = tenths;
            UpdateTimerText();
        }
    }

    // Called by PlayerController when the player is hit
    public void PlayerHit()
    {
        if (!gameActive) return;

        currentLives--;
        UpdateLivesText();

        if (currentLives <= 0)
        {
            EndGame();
        }
    }

    // Called by PlayerHeadHitbox when the player picks up a healing object
    public void Heal()
    {
        if (!gameActive) return;

        if (currentLives < maxLives)
        {
            currentLives++;
            UpdateLivesText();
        }
    }

    void EndGame()
    {
        gameActive = false;

        if (finalTimeText != null)
            finalTimeText.text = "You lasted " + survivalTime.ToString("F1") + " seconds";

        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        // Stop both spawners
        ObjectSpawner spawner = FindFirstObjectByType<ObjectSpawner>();
        if (spawner != null) spawner.StopSpawning();

        HealthSpawner healthSpawner = FindFirstObjectByType<HealthSpawner>();
        if (healthSpawner != null) healthSpawner.StopSpawning();
    }

    // Hook this to the Restart button's OnClick
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Hook this to the Quit button's OnClick
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public bool IsGameActive()
    {
        return gameActive;
    }

    public float GetSurvivalTime()
    {
        return survivalTime;
    }

    void UpdateLivesText()
    {
        if (livesText != null) livesText.text = "Lives: " + currentLives;
    }

    void UpdateTimerText()
    {
        if (timerText != null) timerText.text = "Time: " + survivalTime.ToString("F1") + "s";
    }
}
