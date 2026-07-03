using UnityEngine;

public class BGMPlayer : MonoBehaviour
{
    [Header("Music Settings")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] [Range(0f, 1f)] private float volume = 0.5f;
    [SerializeField] private bool useFade = true;

    void Start()
    {
        if (backgroundMusic != null)
        {
            // Pass the clip, volume, and fade preference to the AudioManager
            AudioManager.Instance.PlayBGM(backgroundMusic, volume, useFade);
        }
        else
        {
            Debug.LogWarning($"BGMPlayer on {gameObject.name} is missing an AudioClip.");
        }
    }
}