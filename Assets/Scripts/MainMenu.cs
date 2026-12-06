using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public DataManager dataManager;

    public void PlayGame()
    {
        // Loads the next scene in buld queue
        //dataManager.ResetData();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ContinueGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        Debug.Log("Quit triggered!");
        Application.Quit();
    }

    public void ToMenu()
    {
        Debug.Log("Menu triggered!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }
}
