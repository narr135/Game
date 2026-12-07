using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class timer : MonoBehaviour
{
    private const float CountdownDuration = 3f;
    private const float ConfirmWindow = 3f;

    private enum Phase
    {
        Start,
        Countdown,
        Playing,
        Paused,
        GameOver
    }

    public float timeLeft = CountdownDuration;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI resultText;

    private Phase phase = Phase.Start;
    private Phase phaseBeforePause = Phase.Start;
    private bool suppressStartUntilRelease;
    private float restartReadyAt;
    private int lastCountdownDisplay;

    private GameObject gameOverScreen;
    private GameObject gameStartScreen;
    private GameObject pauseScreen;
    private GameObject gameName;
    private GameObject startInstructions;

    private Player1Movement player1Movement;
    private Player2Movement player2Movement;

    public Button continueButton;
    public Button restartButton;
    public Button exitButton;

    [Header("Rebind Menu")]
    public Button rebindButton;
    public GameObject pauseMenuPanel;
    public GameObject rebindMenuPanel;

    private bool confirmRestart;
    private bool confirmExit;
    private float confirmDeadline;
    private TextMeshProUGUI restartLabel;
    private TextMeshProUGUI exitLabel;
    private string restartDefaultText;
    private string exitDefaultText;

    public bool timerActive => phase == Phase.Countdown;
    public bool gameEnded => phase == Phase.GameOver ||
                             (phase == Phase.Paused && phaseBeforePause == Phase.GameOver);
    public bool gameStarted => phase == Phase.Playing || phase == Phase.GameOver ||
                               (phase == Phase.Paused &&
                                (phaseBeforePause == Phase.Playing || phaseBeforePause == Phase.GameOver));
    public bool gamePaused => phase == Phase.Paused;

    private void Start()
    {
        Time.timeScale = 1f;
        timeLeft = CountdownDuration;

        var player1 = FindSceneObject("Player1");
        var player2 = FindSceneObject("Player2");
        gameName = FindSceneObject("GAME NAME");
        pauseScreen = FindSceneObject("Pause Menu");
        gameOverScreen = FindSceneObject("Game Over");
        gameStartScreen = FindSceneObject("Game Start");
        startInstructions = FindSceneObject("Start Instructions");
        resultText ??= FindSceneObject("Result Text")?.GetComponent<TextMeshProUGUI>();

        player1Movement = player1.GetComponent<Player1Movement>();
        player2Movement = player2.GetComponent<Player2Movement>();

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        if (rebindMenuPanel != null) rebindMenuPanel.SetActive(false);
        if (continueButton != null) continueButton.gameObject.SetActive(true);

        ConfigureConfirmationLabels();
        ResetConfirmations();
        ResetToStartScreen();

        if (rebindButton != null)
            rebindButton.onClick.AddListener(OpenRebindMenu);

        if (continueButton != null) continueButton.onClick.AddListener(GameContinue);
        if (restartButton != null) restartButton.onClick.AddListener(RequestRestart);
        if (exitButton != null) exitButton.onClick.AddListener(RequestExit);
    }

    private void Update()
    {
        UpdateConfirmations();

        var input = GameInput.Instance;
        if (input == null) return;

        bool rebindOpen = rebindMenuPanel != null && rebindMenuPanel.activeSelf;

        if (rebindOpen)
        {
            if (input.CancelPressed)
                CloseRebindMenu();

            return;
        }

        if (input.CancelPressed)
        {
            if (phase == Phase.Paused)
                ResumeGame();
            else
                PauseGame();

            return;
        }

        if (phase == Phase.Paused)
            return;

        if (phase == Phase.Start)
        {
            if (suppressStartUntilRelease)
            {
                if (!input.BothFireHeld)
                    suppressStartUntilRelease = false;

                return;
            }

            if (input.BothFireHeld)
                StartCountdown();

            return;
        }

        if (phase == Phase.Countdown)
        {
            if (!input.BothFireHeld)
                CancelCountdown();
            else
                TickCountdown();

            return;
        }

        if (phase == Phase.GameOver && input.BothFireHeld && Time.unscaledTime >= restartReadyAt)
            GameRestart();
    }

    private void StartCountdown()
    {
        phase = Phase.Countdown;
        timeLeft = CountdownDuration;
        lastCountdownDisplay = 3;
        timerText.enabled = true;
        timerText.text = "3";
        GameAudio.Instance?.Play(Sfx.Tick, 0.6f);
        gameStartScreen.SetActive(true);
        startInstructions.SetActive(false);
        gameName.SetActive(false);
        SetPlayersEnabled(false);
    }

    private void TickCountdown()
    {
        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            GameStart();
            return;
        }

        int display = Mathf.CeilToInt(timeLeft);
        if (display != lastCountdownDisplay)
        {
            lastCountdownDisplay = display;
            if (display > 0)
                GameAudio.Instance?.Play(Sfx.Tick, 0.6f);
        }

        timerText.text = display.ToString();
    }

    private void CancelCountdown()
    {
        phase = Phase.Start;
        timeLeft = CountdownDuration;
        timerText.enabled = false;
        startInstructions.SetActive(true);
        gameName.SetActive(true);
        gameStartScreen.SetActive(true);
        SetPlayersEnabled(false);
    }

    private void PauseGame()
    {
        if (phase == Phase.Paused)
            return;

        phaseBeforePause = phase;
        phase = Phase.Paused;
        Time.timeScale = 0f;
        GameAudio.Instance?.Play(Sfx.UiClick);

        if (pauseScreen != null) pauseScreen.SetActive(true);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (gameStartScreen != null) gameStartScreen.SetActive(false);
        if (continueButton != null)
            continueButton.gameObject.SetActive(phaseBeforePause != Phase.GameOver);

        SetPlayersEnabled(false);
        ResetConfirmations();
        SelectButton(continueButton != null && continueButton.gameObject.activeSelf
            ? continueButton
            : restartButton);
    }

    private void ResumeGame()
    {
        if (phase != Phase.Paused)
            return;

        Phase resumePhase = phaseBeforePause;
        phase = resumePhase;
        Time.timeScale = 1f;
        GameAudio.Instance?.Play(Sfx.UiClick);

        if (pauseScreen != null) pauseScreen.SetActive(false);
        if (rebindMenuPanel != null) rebindMenuPanel.SetActive(false);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        if (continueButton != null) continueButton.gameObject.SetActive(true);

        ResetConfirmations();
        ClearSelection();

        if (resumePhase == Phase.GameOver)
        {
            phase = Phase.GameOver;
            ShowGameOverScreen();
            SetPlayersEnabled(false);
            return;
        }

        if (resumePhase == Phase.Playing)
        {
            phase = Phase.Playing;
            SetPlayersEnabled(true);
            return;
        }

        ResetToStartScreen();
        suppressStartUntilRelease = true;
    }

    private void ResetToStartScreen()
    {
        phase = Phase.Start;
        timeLeft = CountdownDuration;
        if (timerText != null) timerText.enabled = false;
        if (startInstructions != null) startInstructions.SetActive(true);
        if (gameName != null) gameName.SetActive(true);
        if (gameStartScreen != null) gameStartScreen.SetActive(true);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (pauseScreen != null) pauseScreen.SetActive(false);
        if (rebindMenuPanel != null) rebindMenuPanel.SetActive(false);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        if (resultText != null) resultText.text = string.Empty;
        SetPlayersEnabled(false);
    }

    public void OpenRebindMenu()
    {
        GameAudio.Instance?.Play(Sfx.UiClick);
        if (rebindMenuPanel != null) rebindMenuPanel.SetActive(true);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        ResetConfirmations();

        if (rebindMenuPanel != null)
        {
            var first = rebindMenuPanel.GetComponentInChildren<Selectable>(false);
            if (first != null) SelectButton(first);
        }
    }

    private void CloseRebindMenu()
    {
        GameAudio.Instance?.Play(Sfx.UiClick);
        if (InputRebinder.Instance != null)
            InputRebinder.Instance.CancelCurrentRebind();

        if (rebindMenuPanel != null) rebindMenuPanel.SetActive(false);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);

        SelectButton(continueButton != null && continueButton.gameObject.activeSelf
            ? continueButton
            : restartButton);
    }

    public void GameContinue()
    {
        if (phase == Phase.Paused)
            ResumeGame();
    }

    public void GameExit()
    {
        Application.Quit();
    }

    private void GameStart()
    {
        phase = Phase.Playing;
        Time.timeScale = 1f;
        timeLeft = CountdownDuration;
        GameAudio.Instance?.Play(Sfx.Confirm, 0.8f);

        if (timerText != null) timerText.enabled = false;
        if (gameStartScreen != null) gameStartScreen.SetActive(false);
        if (startInstructions != null) startInstructions.SetActive(false);
        if (gameName != null) gameName.SetActive(false);
        if (pauseScreen != null) pauseScreen.SetActive(false);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);

        SetPlayersEnabled(true);
        ClearSelection();
    }

    public void GameRestart()
    {
        Time.timeScale = 1f;
        phase = Phase.Start;
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (gameStartScreen != null) gameStartScreen.SetActive(false);
        if (pauseScreen != null) pauseScreen.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GameOver()
    {
        phase = Phase.GameOver;
        Time.timeScale = 1f;
        restartReadyAt = Time.unscaledTime + 0.5f;
        GameAudio.Instance?.Play(Sfx.GameOver);

        if (timerText != null) timerText.enabled = false;
        if (gameStartScreen != null) gameStartScreen.SetActive(false);
        if (startInstructions != null) startInstructions.SetActive(false);
        if (gameName != null) gameName.SetActive(false);
        if (pauseScreen != null) pauseScreen.SetActive(false);
        if (rebindMenuPanel != null) rebindMenuPanel.SetActive(false);

        SetPlayersEnabled(false);
        ShowGameOverScreen();
        UpdateResultText();
        ClearSelection();
    }

    private void ShowGameOverScreen()
    {
        if (gameOverScreen != null) gameOverScreen.SetActive(true);
        UpdateResultText();
    }

    private void UpdateResultText()
    {
        if (resultText == null)
            return;

        bool p1Dead = player1Movement == null || player1Movement.Health <= 0f;
        bool p2Dead = player2Movement == null || player2Movement.Health <= 0f;

        if (p1Dead && p2Dead)
            resultText.text = "DRAW";
        else if (p2Dead)
            resultText.text = "PLAYER 1 WINS";
        else if (p1Dead)
            resultText.text = "PLAYER 2 WINS";
        else
            resultText.text = "GAME OVER";
    }

    private void RequestRestart()
    {
        if (phase != Phase.Paused)
            return;

        if (confirmRestart)
        {
            GameAudio.Instance?.Play(Sfx.Confirm);
            ResetConfirmations();
            GameRestart();
            return;
        }

        GameAudio.Instance?.Play(Sfx.UiClick);
        ResetConfirmations();
        confirmRestart = true;
        confirmDeadline = Time.unscaledTime + ConfirmWindow;
        if (restartLabel != null) restartLabel.text = "Confirm?";
    }

    private void RequestExit()
    {
        if (phase != Phase.Paused)
            return;

        if (confirmExit)
        {
            GameAudio.Instance?.Play(Sfx.Confirm);
            ResetConfirmations();
            GameExit();
            return;
        }

        GameAudio.Instance?.Play(Sfx.UiClick);
        ResetConfirmations();
        confirmExit = true;
        confirmDeadline = Time.unscaledTime + ConfirmWindow;
        if (exitLabel != null) exitLabel.text = "Confirm?";
    }

    private void ConfigureConfirmationLabels()
    {
        if (restartButton != null)
        {
            restartLabel = restartButton.GetComponentInChildren<TextMeshProUGUI>();
            restartDefaultText = restartLabel != null ? restartLabel.text : "Restart";
        }

        if (exitButton != null)
        {
            exitLabel = exitButton.GetComponentInChildren<TextMeshProUGUI>();
            exitDefaultText = exitLabel != null ? exitLabel.text : "Exit";
        }
    }

    private void UpdateConfirmations()
    {
        if (!confirmRestart && !confirmExit)
            return;

        if (Time.unscaledTime < confirmDeadline)
            return;

        ResetConfirmations();
    }

    private void ResetConfirmations()
    {
        confirmRestart = false;
        confirmExit = false;

        if (restartLabel != null) restartLabel.text = restartDefaultText;
        if (exitLabel != null) exitLabel.text = exitDefaultText;
    }

    private void SetPlayersEnabled(bool isEnabled)
    {
        if (player1Movement != null) player1Movement.enabled = isEnabled;
        if (player2Movement != null) player2Movement.enabled = isEnabled;
    }

    private static void SelectButton(Selectable selectable)
    {
        if (selectable == null || EventSystem.current == null)
            return;

        EventSystem.current.SetSelectedGameObject(selectable.gameObject);
    }

    private static void ClearSelection()
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    private static GameObject FindSceneObject(string name)
    {
        var found = GameObject.Find(name);
        if (found != null)
            return found;

        var roots = SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var root in roots)
        {
            var transforms = root.GetComponentsInChildren<Transform>(true);
            foreach (var t in transforms)
            {
                if (t.name == name)
                    return t.gameObject;
            }
        }

        return null;
    }
}
