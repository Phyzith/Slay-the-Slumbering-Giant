using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public DataManager dataManager;

    void Awake()
    {
        Time.timeScale = 1f;
        UIManager.isPaused = false;
    }

    public void PlayGame()
    {
        // Loads the next scene in buld queue
        //dataManager.ResetData();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        Time.timeScale = 1f;
    }

    public void ContinueGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        Time.timeScale = 1f;
    }

    public void QuitGame()
    {
        Debug.Log("Quit triggered!");
        Time.timeScale = 1f;
        Application.Quit();
    }

    public void ToMenu()
    {
        Debug.Log("Menu triggered!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        Time.timeScale = 1f;
    }
}
