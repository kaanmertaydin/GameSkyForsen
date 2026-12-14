using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] public GameObject pageContainer;
    [SerializeField] public GameObject mainMenuContainer;
    [SerializeField] public GameObject settingsMenuContainer;
    [SerializeField] public Button resumeButton;
    [SerializeField] public Button settingsButton;
    [SerializeField] public Button backButton;
    public static bool isPaused;

    [SerializeField] private AudioClip clickClip;
    void Awake()
    {
        Time.timeScale = 1f;
        isPaused = false;
    }
    void Start()
    {
        resumeButton.onClick.AddListener(ResumeGame);
        settingsButton.onClick.AddListener(OpenSettingsMenu);
        backButton.onClick.AddListener(OpenMainMenu);

        resumeButton.onClick.AddListener(PlayClickSFX);
        settingsButton.onClick.AddListener(PlayClickSFX);
        backButton.onClick.AddListener(PlayClickSFX);

        pageContainer.SetActive(false);
        mainMenuContainer.SetActive(false);
        settingsMenuContainer.SetActive(false);
    }

    void Update()
    {
        if(!isPaused && !ArenaManager.isFinished)
        {
            Time.timeScale = 1f;
        }
        if(isPaused && ArenaManager.isFinished)
        {
            Time.timeScale = 0f;
        }
        else if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (!isPaused)
            {
                PauseGame();
                OpenMainMenu();
            }
            else
            {
                ResumeGame();
            }
        }
    }
    public void OpenMainMenu()
    {
        mainMenuContainer.SetActive(true);
        settingsMenuContainer.SetActive(false);
    }
    public void OpenSettingsMenu()
    {
        mainMenuContainer.SetActive(false);
        settingsMenuContainer.SetActive(true);
    }
    public void PauseGame()
    {
        pageContainer.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }
    public void ResumeGame()
    {
        pageContainer.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;  
    }
    public void PlayClickSFX()
    {
        AudioManager.Instance.PlaySFX(clickClip,transform,1f);
    }
}
