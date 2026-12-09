using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject mainMenuPanel;

    [Header("Game UI")]
    [SerializeField] private GameObject gameHUD;

    private void Awake()
    {
        Time.timeScale = 0f;
    }

    private void Start()
    {
        mainMenuPanel.SetActive(true);
    }

    public void StartGame()
    {
        mainMenuPanel.SetActive(false);

        if (gameHUD != null)
            gameHUD.SetActive(true);

        Time.timeScale = 1f;
    }
}