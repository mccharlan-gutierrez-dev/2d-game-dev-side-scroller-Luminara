using UnityEngine;

public class uiManager : MonoBehaviour
{
    public static uiManager Instance;

    public GameObject pauseCanvas;

    bool isPaused;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        
        pauseCanvas.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) unPause();
            else pause();
        }
    }

    public void pause()
    {
        if (isPaused) return;

        pauseCanvas.SetActive(true); 
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void unPause()
    {
        if (!isPaused) return;

        pauseCanvas.SetActive(false); 
        Time.timeScale = 1f;
        isPaused = false;
    }
}