using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static bool gameOver = false;
    public static GameManager Instance { get; private set; }

    public float speedIncreasePerSecond = 0.04f;
    public float maxSpeedMultiplier = 2.25f;

    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public TMP_Text highScoreText;
    public Button retryButton;

    private float aliveTimer;

    public static float PipeSpeedMultiplier
    {
        get
        {
            if (Instance == null || gameOver)
            {
                return 1f;
            }

            return Mathf.Min(
                1f + Instance.aliveTimer * Instance.speedIncreasePerSecond,
                Instance.maxSpeedMultiplier
            );
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        gameOver = false;
        aliveTimer = 0f;
    }

    private void Start()
    {
        NeonVisuals.EnsureInstance();
        SetupGameOverUi();
        HideGameOver();
    }

    private void Update()
    {
        if (!gameOver)
        {
            aliveTimer += Time.deltaTime;
        }
    }

    public static void EnsureInstance()
    {
        if (Instance != null) return;

        GameObject managerObject = new GameObject("GameManager");
        managerObject.AddComponent<GameManager>();
    }

    public static void ResetGameState()
    {
        gameOver = false;

        if (Instance != null)
        {
            Instance.aliveTimer = 0f;
            Instance.HideGameOver();
        }
    }

    public static void ShowGameOver(int finalScore)
    {
        EnsureInstance();
        Instance.GameOver(finalScore);
    }

    public void GameOver(int finalScore)
    {
        if (gameOver) return;

        gameOver = true;
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (finalScore > highScore)
        {
            highScore = finalScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = "Score Terakhir : " + finalScore;
        }

        if (highScoreText != null)
        {
            highScoreText.text = "Score Tertinggi : " + highScore;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        AudioManager.Play(AudioManager.SFX.Restart);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void HideGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    private void SetupGameOverUi()
    {
        if (gameOverPanel == null)
        {
            CreateDefaultGameOverUi();
        }

        if (retryButton != null)
        {
            retryButton.onClick.RemoveListener(RestartGame);
            retryButton.onClick.AddListener(RestartGame);
        }
    }

    private void CreateDefaultGameOverUi()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();

        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        GameObject panel = new GameObject("Game Over Panel");
        panel.transform.SetParent(canvas.transform, false);
        gameOverPanel = panel;

        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.72f);

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        TMP_Text titleText = CreateText("Coba Lagi", panel.transform, 42, new Vector2(0f, 72f));
        titleText.fontStyle = FontStyles.Bold;

        finalScoreText = CreateText("Score Terakhir : 0", panel.transform, 30, new Vector2(0f, 16f));
        highScoreText = CreateText("Score Tertinggi : 0", panel.transform, 26, new Vector2(0f, -30f));

        retryButton = CreateRetryButton(panel.transform);
    }

    private TMP_Text CreateText(string text, Transform parent, float fontSize, Vector2 position)
    {
        GameObject textObject = new GameObject(text);
        textObject.transform.SetParent(parent, false);

        TMP_Text tmpText = textObject.AddComponent<TextMeshProUGUI>();
        tmpText.text = text;
        tmpText.fontSize = fontSize;
        tmpText.alignment = TextAlignmentOptions.Center;
        tmpText.color = Color.white;

        RectTransform rect = tmpText.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(360f, 64f);

        return tmpText;
    }

    private Button CreateRetryButton(Transform parent)
    {
        GameObject buttonObject = new GameObject("Button Mulai Ulang");
        buttonObject.transform.SetParent(parent, false);

        Image buttonImage = buttonObject.AddComponent<Image>();
        buttonImage.color = new Color(1f, 0.78f, 0.22f, 1f);

        Button button = buttonObject.AddComponent<Button>();

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = new Vector2(0f, -96f);
        buttonRect.sizeDelta = new Vector2(220f, 56f);

        TMP_Text buttonText = CreateText("Mulai Ulang", buttonObject.transform, 26, Vector2.zero);
        buttonText.color = new Color(0.1f, 0.1f, 0.12f, 1f);

        RectTransform textRect = buttonText.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        return button;
    }
}
