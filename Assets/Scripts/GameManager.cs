
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject deathPanel;
    public GameObject winPanel;

    private bool gameEnded = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    public void PlayerDied()
    {
        if (gameEnded) return;

        gameEnded = true;
        EndGame();
        deathPanel.SetActive(true);
    }

    public void PlayerWon()
    {
        if (gameEnded) return;

        gameEnded = true;
        EndGame();
        winPanel.SetActive(true);
    }

    void EndGame()
    {
       
        PlayerMovement movement =
            FindFirstObjectByType<PlayerMovement>();

        MouseLook mouseLook =
            FindFirstObjectByType<MouseLook>();

        if (movement != null)
            movement.enabled = false;

        if (mouseLook != null)
            mouseLook.enabled = false;

       
        Time.timeScale = 0f;

       
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}
