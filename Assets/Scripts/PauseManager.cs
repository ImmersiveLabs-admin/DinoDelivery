using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gameOverPanel;

    private bool isPaused = false;

    private void Start()
    {
        pauseMenuPanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // No permitir pausar desde el menú principal o Game Over.
            if (mainMenuPanel != null && mainMenuPanel.activeSelf)
                return;

            if (gameOverPanel != null && gameOverPanel.activeSelf)
                return;

            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused)
            return;

        isPaused = true;
        pauseMenuPanel.SetActive(true);

        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;
        pauseMenuPanel.SetActive(false);

        AudioListener.pause = false;
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        isPaused = false;

        AudioListener.pause = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void QuitGame()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;

        Application.Quit();
        Debug.Log("Saliendo del juego...");
    }
}