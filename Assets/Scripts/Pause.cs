using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{

    public GameObject pauseMenu;
    private bool paused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (pauseMenu != null)
            pauseMenu.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (paused)
                Resume();
            else
                Pausar();
        }
    }

    public void Pausar()
    {
        Time.timeScale = 0f;
        paused = true;
        if (pauseMenu != null)
            pauseMenu.SetActive(true);
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        paused = false;
        if (pauseMenu != null)
            pauseMenu.SetActive(false);
    }

}
