using UnityEngine;
using UnityEngine.SceneManagement;

public class Pausemanager : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel;
    public string mainMenuSceneName = "MainMenu";

    [Header("Jugador")]
    public MonoBehaviour playerControlScript; // Arrastra aquí el script que mueve la cámara/jugador

    private bool isPaused = false;

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (playerControlScript is MonsterSandbox.SandboxPlayer player && player.RoundOver) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    // Forzamos el cursor desbloqueado en cada frame mientras esté pausado
    void LateUpdate()
    {
        if (isPaused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        if (playerControlScript != null) playerControlScript.enabled = false; // Apaga la cámara

        Time.timeScale = 0f;
        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (playerControlScript != null) playerControlScript.enabled = true; // Prende la cámara

        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(mainMenuSceneName);
    }
}