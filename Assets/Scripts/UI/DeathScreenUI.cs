using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;



public class DeathScreenUI : MonoBehaviour
{
    [SerializeField] public GameObject deathScreenContainer;
    [SerializeField] public PlayerHealth playerHealth;
    [SerializeField] public GameObject player;
    [SerializeField] public Button restartButton;

    [SerializeField] private AudioClip clickClip;

    void Start()
    {
        restartButton.onClick.AddListener(RestartGame);
        restartButton.onClick.AddListener(PlayClickSFX);

        deathScreenContainer.SetActive(false);
        playerHealth.OnDeath += OnPlayerDeath;
    }

    public void OnPlayerDeath()
    {
        deathScreenContainer.SetActive(true);
        AudioManager.Instance.PlayDefeatMusic();
        PauseMenu.isPaused = true;
        ArenaManager.isFinished = true;
    }
    public void RestartGame()
    {
        deathScreenContainer.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void PlayClickSFX()
    {
        AudioManager.Instance.PlaySFX(clickClip,transform,1f);
    }
}
