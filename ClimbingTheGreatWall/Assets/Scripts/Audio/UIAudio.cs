using UnityEngine;

public class UIAudio : MonoBehaviour
{
    public AudioClip buttonClick;

    public void PlayButtonClick()
    {
        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(buttonClick, .1f);
        }
    }
}
