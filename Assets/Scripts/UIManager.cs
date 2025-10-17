using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject pausePanel;
    public GameObject levelCompletePanel;
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public GameObject timer;
    public GameObject score;
    public GameObject hearts;
    public GameObject pause;
    private bool waitingForRestart = false;

    private ScoreDisplay sd;


    [Header("Level Complete")]
    public Text levelCompleteCountdownText;
    public float autoAdvanceDelay = 3f; // seconds before automatically advance

    private Coroutine autoAdvanceRoutine;

     public static UIManager Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);             // prevents duplicates
        }
    }

    void Start()
    {
        AudioManager.Instance.PlayMusic(AudioManager.Instance.musicClip);
        mainMenuPanel?.SetActive(true);
        Time.timeScale = 0f;
        // Ensure all panels hidden except main menu if present
        if (mainMenuPanel != null) ShowMainMenu();
        HideAllInGamePanels();
    }

    // in Awake or OnEnable
void OnEnable()
{
    SceneManager.sceneLoaded += OnSceneLoaded;
}
void OnDisable()
{
    SceneManager.sceneLoaded -= OnSceneLoaded;
}

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // show/hide HUD appropriately
        if (timer) timer.SetActive(true);
        if (score) score.SetActive(true);
        if (hearts) hearts.SetActive(true);
        if (pause) pause.SetActive(true);

        // find the LevelTimer that's in the newly loaded scene
        LevelTimer lt = FindFirstObjectByType<LevelTimer>();
        sd = FindFirstObjectByType<ScoreDisplay>();
        if (lt != null)
        {
            lt.ResetTimer();
        }

        // Make sure timeScale is normal
        Time.timeScale = 1f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        HideAllInGamePanels();
        if (sd != null)
        {
            sd.ResetScore();
        }
       

        // set flag so OnSceneLoaded knows what to do
        waitingForRestart = true;
        SceneManager.sceneLoaded += OnSceneLoaded_Restart;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnSceneLoaded_Restart(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded_Restart; // unsubscribe
        waitingForRestart = false;

        HealthBar hb = Object.FindFirstObjectByType<HealthBar>();
        if (hb == null)
        {
            Debug.LogWarning("Restart: HealthBar not found in OnSceneLoaded.");
        }
        else
        {
            hb.SetHealth(3);
        }

        HideAllInGamePanels();
        if (timer) timer.SetActive(true);
        if (score) score.SetActive(true);
        if (hearts) hearts.SetActive(true);
        if (pause) pause.SetActive(true);
    }


    public void HideAllInGamePanels()
    {
        if (pausePanel) pausePanel.SetActive(false);
        if (levelCompletePanel) levelCompletePanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (winPanel) winPanel.SetActive(false);
        if (timer) timer.SetActive(false);
        if (score) score.SetActive(false);
        if (hearts) hearts.SetActive(false);
        if (pause) pause.SetActive(false);
    }

     public void HideAllHudElements()
    {
        if (score) score.SetActive(false);
        if (timer) timer.SetActive(false);
        if (hearts) hearts.SetActive(false);
        if (pause) pause.SetActive(false);
    }

    // --- Main Menu
    public void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        HideAllInGamePanels();
    }
    public void StartGame(string firstSceneName)
    {
        Time.timeScale = 1f;
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false); // hide menu immediately
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (winPanel) winPanel.SetActive(false);
        if (timer) timer.SetActive(true);
        timer.SetActive(true);
        score.SetActive(true);
        hearts.SetActive(true);
        pause.SetActive(true);
        SceneManager.LoadScene(firstSceneName);
    }

    public void TogglePause()
    {
        if (pausePanel == null) return;
        bool active = !pausePanel.activeSelf;
        pausePanel.SetActive(active);
        Time.timeScale = active ? 0f : 1f;
        HideAllHudElements();
    }
    public void Resume()
    {
        if (pausePanel) pausePanel.SetActive(false);
        Time.timeScale = 1f;
        timer.SetActive(true);
        score.SetActive(true);
        hearts.SetActive(true);
        pause.SetActive(true);
    }

    public void ShowLevelComplete()
    {
        if (sd != null)
        {
            sd.ResetScore();
        }
        if (levelCompletePanel == null) return;
        levelCompletePanel.SetActive(true);
        if (autoAdvanceRoutine != null) StopCoroutine(autoAdvanceRoutine);
        autoAdvanceRoutine = StartCoroutine(AutoAdvanceRoutine());
        HideAllHudElements();
        
    }

    IEnumerator AutoAdvanceRoutine()
    {
        float elasped = 0f;
        while (elasped < autoAdvanceDelay)
        {
            elasped += Time.unscaledDeltaTime;
            yield return null;
        }
        levelCompletePanel.SetActive(false);
        timer.SetActive(true);
        score.SetActive(true);
        hearts.SetActive(true);
        pause.SetActive(true);
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); // fallback
    }

    public void CancelAutoAdvance()
    {
        if (autoAdvanceRoutine != null) StopCoroutine(autoAdvanceRoutine);
    }

    public void ShowGameOver()
    {
        if (gameOverPanel) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
        HideAllHudElements();
        
    }

    public void ShowWin()
    {
        if (winPanel) winPanel.SetActive(true);
        HideAllHudElements();

    }


    public void LoadSceneByName(string name) => SceneManager.LoadScene(name);
    public void LoadSceneByIndex(int idx) => SceneManager.LoadScene(idx);
    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
