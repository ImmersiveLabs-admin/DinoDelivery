using UnityEngine;

public class QuitGameController : MonoBehaviour
{
    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}