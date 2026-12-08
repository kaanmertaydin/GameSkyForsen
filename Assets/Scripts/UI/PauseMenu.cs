using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{

    [SerializeField] public GameObject pauseMenuContainer;
    [SerializeField] public Button resumeButton;
    public static bool isPaused;

    void Start()
    {
        resumeButton.onClick.AddListener(ResumeGame);
        pauseMenuContainer.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (!isPaused)
            {
                PauseGame();
            }
            else
            {
                ResumeGame();
            }
        }
    }
    public void PauseGame()
    {
        pauseMenuContainer.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }
    public void ResumeGame()
    {
        pauseMenuContainer.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;  
    }
}
