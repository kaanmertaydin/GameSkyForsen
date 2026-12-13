using UnityEngine;
using UnityEngine.UI;

public class MainScreen : MonoBehaviour
{
    [SerializeField] public GameObject mainScreenContainer;
    [SerializeField] public Button startButton;

    [SerializeField] private AudioClip clickClip;
    void Start()
    {
        startButton.onClick.AddListener(StartGame);
        startButton.onClick.AddListener(PlayClickSFX);
        
        PauseMenu.isPaused = true;
        ArenaManager.isFinished = true;

        mainScreenContainer.SetActive(true);
        AudioManager.Instance.PlayMainMenuBGM();
    }

    void Update()
    {
        
    }
    public void StartGame()
    {
        mainScreenContainer.SetActive(false);
        AudioManager.Instance.PlayMainBGM();
        PauseMenu.isPaused = false;
        ArenaManager.isFinished = false;
    }
    public void PlayClickSFX()
    {
        AudioManager.Instance.PlaySFX(clickClip,transform,1f);
    }
}
