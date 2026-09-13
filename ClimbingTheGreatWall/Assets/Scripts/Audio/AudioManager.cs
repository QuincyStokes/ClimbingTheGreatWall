using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Pool Settings")]
    [SerializeField] private int initialPoolSize = 10;
    [SerializeField] private bool canGrow = true;

    [Header("BGM Settings")]
    [SerializeField] private float defaultFadeDuration = 1.0f;
    private AudioSource bgmSourceA;
    private AudioSource bgmSourceB;
    private AudioSource activeBgmSource;
    private Coroutine fadeCoroutine;
    private List<AudioSource> pool = new List<AudioSource>();
    [SerializeField] private AudioMixerGroup sfxAMG;
    [SerializeField] private AudioMixerGroup musicAMG;
    [SerializeField] private AudioMixer masterMixer;


    //* ------ Drawing ----- *//
    private AudioSource drawingSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializePool();
        InitializeBGM();
        InitializeDrawingSource();
    }

    private void InitializeBGM()
    {
        // Setup dedicated BGM sources
        bgmSourceA = gameObject.AddComponent<AudioSource>();
        bgmSourceB = gameObject.AddComponent<AudioSource>();

        bgmSourceA.outputAudioMixerGroup = musicAMG;
        bgmSourceB.outputAudioMixerGroup = musicAMG;
        bgmSourceA.loop = true;
        bgmSourceB.loop = true;
        bgmSourceA.playOnAwake = false;
        bgmSourceB.playOnAwake = false;
    }

    private void InitializePool()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateNewAudioSource();
        }
    }

    private AudioSource CreateNewAudioSource()
    {
        GameObject audioObj = new GameObject("Pooled_AudioSource");
        audioObj.transform.SetParent(transform);
        
        AudioSource source = audioObj.AddComponent<AudioSource>();
        source.playOnAwake = false;
        
        source.outputAudioMixerGroup = sfxAMG;

        pool.Add(source);
        return source;
    }

    private AudioSource GetAvailableSource()
    {
        // Find the first source that isn't currently playing a sound
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].isPlaying)
            {
                return pool[i];
            }
        }

        // If all are busy and we are allowed to grow, make a new one
        if (canGrow)
        {
            return CreateNewAudioSource();
        }

        // Return null if pool is full and can't grow
        Debug.LogWarning("AudioManager: Pool is full and growth is disabled.");
        return null;
    }

    /// <summary>
    /// Plays a sound effect using an available source from the pool.
    /// </summary>
    public void PlaySFX(AudioClip clip,  float pitchOffset, float volume = 1f,float pitch = 1f )
    {
        if (clip == null)
        {
            Debug.LogWarning("AudioManager: Attempted to play a null AudioClip.");
            return;
        }

        AudioSource source = GetAvailableSource();
        if (source != null)
        {
            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.pitch -= Random.Range(-pitchOffset, pitchOffset);
            source.Play();
        }
    }

    // --- BGM API ---
    /// <summary>
    /// Plays background music and smoothly crossfades if another track is already playing.
    /// </summary>
    public void PlayBGM(AudioClip clip, float targetVolume = 0.5f, bool fade = true)
    {
        if (clip == null) return;

        // If the requested track is already playing, do nothing
        if (activeBgmSource != null && activeBgmSource.clip == clip) return;

        // Determine which source to fade into
        AudioSource newSource = (activeBgmSource == bgmSourceA) ? bgmSourceB : bgmSourceA;
        AudioSource oldSource = activeBgmSource;

        newSource.clip = clip;
        newSource.volume = fade ? 0 : targetVolume;
        newSource.Play();

        activeBgmSource = newSource;

        if (fade)
        {
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            fadeCoroutine = StartCoroutine(CrossfadeBGM(oldSource, newSource, targetVolume, defaultFadeDuration));
        }
        else
        {
            if (oldSource != null) oldSource.Stop();
            newSource.volume = targetVolume;
        }
    }

    private IEnumerator CrossfadeBGM(AudioSource oldSource, AudioSource newSource, float targetVolume, float duration)
    {
        float time = 0;
        float startOldVolume = oldSource != null ? oldSource.volume : 0;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            if (oldSource != null) oldSource.volume = Mathf.Lerp(startOldVolume, 0, t);
            newSource.volume = Mathf.Lerp(0, targetVolume, t);

            yield return null;
        }

        if (oldSource != null) oldSource.Stop();
    }


    private void InitializeDrawingSource()
    {
        GameObject obj = new GameObject("Drawing_AudioSource");
        obj.transform.SetParent(transform);
        drawingSource = obj.AddComponent<AudioSource>();
        drawingSource.loop = true;
        drawingSource.playOnAwake = false;
    }

// Call InitializeDrawingSource() inside your Awake() method!

    public void StartDrawingSFX(AudioClip clip, float volume = 0.5f)
    {
        if (clip == null) return;

        // Only assign and play if it's a new clip or wasn't playing
        if (drawingSource.clip != clip)
        {
            drawingSource.clip = clip;
            drawingSource.volume = volume;
        }

        if (!drawingSource.isPlaying)
        {
            drawingSource.Play();
        }
    }

    public void PauseDrawingSFX()
    {
        if (drawingSource != null && drawingSource.isPlaying)
        {
            drawingSource.Pause();
        }
    }

    public void StopDrawingSFX()
    {
        if (drawingSource != null)
        {
            drawingSource.Stop();
        }
    }

    //Settings
    
    public void ChangeSFXVolume(float volume)
    {
        masterMixer.SetFloat("SFXVolume", volume);
    }

    public void ChangeMusicVolume(float volume)
    {
        masterMixer.SetFloat("MusicVolume", volume);
    }

    public float GetVolume(string param)
    {
        masterMixer.GetFloat(param, out float f);
        return f;
    }

    
}