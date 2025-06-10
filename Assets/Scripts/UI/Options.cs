using UnityEngine;
using UnityEngine.SceneManagement;

public class Options : MonoBehaviour
{
    public GameObject pausePanel; 
    public GameObject optionsPanel; 
    public GameObject savePanel; 
    public GameObject btnAtras; 
    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f; 
        isPaused = false;
    }

    void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void OpenOptions()
    {
        optionsPanel.SetActive(true);
        pausePanel.SetActive(false);
    }

    public void BackFromOptions()
    {
        optionsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void OpenSavePanel()
    {
        savePanel.SetActive(true);
        pausePanel.SetActive(false);
    }

    public void BackFromSave()
    {
        savePanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void OpenLevels()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("LevelsScene");
    }

    public void ExitMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("Menu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}