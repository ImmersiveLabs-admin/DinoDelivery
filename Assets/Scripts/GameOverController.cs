using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreValue;

    private bool gameEnded = false;

    private void Start()
    {
        gameOverPanel.SetActive(false);

        TimerManager timer =
            FindFirstObjectByType<TimerManager>();

        if (timer != null)
            timer.OnTimeExpired += ShowGameOver;
    }

    private void OnDestroy()
    {
        TimerManager timer =
            FindFirstObjectByType<TimerManager>();

        if (timer != null)
            timer.OnTimeExpired -= ShowGameOver;
    }

    private void ShowGameOver()
    {
        if (gameEnded) return;

        gameEnded = true;

        gameOverPanel.SetActive(true);

        OrderManager orderManager = OrderManager.Instance;

        if (orderManager != null)
        {
            finalScoreValue.text =
                orderManager.Score.ToString();
        }

        Time.timeScale = 0f;

        Debug.Log("PARTIDA TERMINADA");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
