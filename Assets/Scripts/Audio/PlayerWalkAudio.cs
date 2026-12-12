using UnityEngine;

public class PlayerWalkAudio : MonoBehaviour
{
    [SerializeField] public AudioClip grassMoveClip;

    public void PlayFootstepSFX()
    {
        AudioManager.Instance.PlaySFX(grassMoveClip,transform,1f);

    }
}
