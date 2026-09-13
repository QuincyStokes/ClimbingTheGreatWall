using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void OnEnable()
    {
        SetSliders();
    }


    public void ChangeSFXVolume(Slider slider)
    {
        AudioManager.Instance.ChangeSFXVolume(slider.value);
    }

    public void ChangeMusicVolume(Slider slider)
    {
        AudioManager.Instance.ChangeMusicVolume(slider.value);
    }

    private void SetSliders()
    {
        musicSlider.value = AudioManager.Instance.GetVolume("MusicVolume");
        sfxSlider.value = AudioManager.Instance.GetVolume("SFXVolume");
    }
}
