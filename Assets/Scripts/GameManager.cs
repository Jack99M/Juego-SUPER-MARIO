using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int world { get; private set; }
    public int stage { get; private set; }
    public int lives { get; private set; }
    public int coins { get; private set; }
    public int score { get; private set; }
    public float timeRemaining { get; private set; }

    private bool timerRunning;

    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
        } else {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) {
            Instance = null;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private bool gameOver;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        HUDManager.Instance?.UpdateTime(Mathf.CeilToInt(timeRemaining));
        HUDManager.Instance?.UpdateScore(score);
        HUDManager.Instance?.UpdateCoins(coins);

        if (gameOver)
        {
            gameOver = false;
            AudioManager.Instance?.PlayGameOver();
        }
        else
        {
            AudioManager.Instance?.PlayGroundMusic();
        }
    }

    private void Start()
    {
        Application.targetFrameRate = 60;

        NewGame();
    }

    private bool warningPlayed;

    private void Update()
    {
        if (!timerRunning) return;

        timeRemaining -= Time.deltaTime * 2.5f;

        if (timeRemaining <= 100f && !warningPlayed)
        {
            warningPlayed = true;
            AudioManager.Instance?.PlayWarning();
        }

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timerRunning = false;
            Player player = FindObjectOfType<Player>();
            if (player != null && !player.dead) {
                player.Death();
            }
        }

        HUDManager.Instance?.UpdateTime(Mathf.CeilToInt(timeRemaining));
    }

    public void NewGame()
    {
        lives = 3;
        coins = 0;
        score = 0;

        LoadLevel(1, 1);
    }

    public void GameOver()
    {
        gameOver = true;
        SceneManager.LoadScene("GameOver");
    }

    public void LoadLevel(int world, int stage)
    {
        this.world = world;
        this.stage = stage;
        timeRemaining = 400f;
        timerRunning = true;
        warningPlayed = false;

        SceneManager.LoadScene($"{world}-{stage}");
    }

    public void NextLevel()
    {
        LoadLevel(world, stage + 1);
    }

    public void ResetLevel(float delay)
    {
        timerRunning = false;
        CancelInvoke(nameof(ResetLevel));
        Invoke(nameof(ResetLevel), delay);
    }

    public void ResetLevel()
    {
        lives--;

        if (lives > 0) {
            SceneManager.LoadScene("LivesDisplay");
        } else {
            GameOver();
        }
    }

    public void StopTimer() => timerRunning = false;

    public void DrainTime()
    {
        timeRemaining = Mathf.Max(0, timeRemaining - 1);
        AddScore(50);
        HUDManager.Instance?.UpdateTime(Mathf.CeilToInt(timeRemaining));
    }

    public void AddCoin()
    {
        coins++;
        AddScore(100);

        if (coins == 100)
        {
            coins = 0;
            AddLife();
        }

        HUDManager.Instance?.UpdateCoins(coins);
        AudioManager.Instance?.PlayCoin();
    }

    public void AddLife()
    {
        lives++;
    }

    public void AddScore(int points)
    {
        score += points;
        HUDManager.Instance?.UpdateScore(score);
    }

    public void AddEnemyKill()
    {
        AddScore(200);
    }

}
