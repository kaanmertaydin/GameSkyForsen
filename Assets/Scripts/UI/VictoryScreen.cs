using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class VictoryScreen : MonoBehaviour
{
    [SerializeField] public GameObject victoryScreenContainer;
    [SerializeField] public Button restartButton;

    [SerializeField] private AudioClip clickClip;

    void Start()
    {
        restartButton.onClick.AddListener(RestartGame);
        restartButton.onClick.AddListener(PlayClickSFX);

        victoryScreenContainer.SetActive(false);
    }

    public void RestartGame()
    {
        victoryScreenContainer.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Victory()
    {
        PauseMenu.isPaused = true;
        victoryScreenContainer.SetActive(true);
        AudioManager.Instance.PlayVictoryMusic();
    }
    public void PlayClickSFX()
    {
        AudioManager.Instance.PlaySFX(clickClip,transform,1f);
    }
}
