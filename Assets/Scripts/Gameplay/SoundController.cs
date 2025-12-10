using UnityEngine;
using System.Collections.Generic;

public class SoundController : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    
    [Header("BGM Settings")]
    [SerializeField] private float bgmVolume = 0.5f;
    [SerializeField] private bool loopBGM = true;
    
    [Header("SFX Settings")]
    [SerializeField] private float sfxVolume = 1f;
    [SerializeField] private int maxSFXChannels = 10; // Số lượng SFX có thể phát cùng lúc
    
    [Header("Audio Clips")]
    [SerializeField] private AudioClip[] bgmClips;
    [SerializeField] private AudioClip[] sfxClips;
    
    // Singleton
    private static SoundController instance;
    public static SoundController Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<SoundController>();
                
                if (instance == null)
                {
                    GameObject go = new GameObject("SoundController");
                    instance = go.AddComponent<SoundController>();
                }
            }
            return instance;
        }
    }
    
    // SFX channels pool
    private List<AudioSource> sfxChannels = new List<AudioSource>();
    private Dictionary<string, AudioClip> bgmDictionary = new Dictionary<string, AudioClip>();
    private Dictionary<string, AudioClip> sfxDictionary = new Dictionary<string, AudioClip>();
    
    void Awake()
    {
        // Singleton pattern
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }
    
    private void Initialize()
    {
        // Create BGM source if not assigned
        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = loopBGM;
            bgmSource.playOnAwake = false;
        }
        
        // Create SFX source if not assigned
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }
        
        // Initialize SFX channels
        for (int i = 0; i < maxSFXChannels; i++)
        {
            AudioSource channel = gameObject.AddComponent<AudioSource>();
            channel.playOnAwake = false;
            sfxChannels.Add(channel);
        }
        
        // Build dictionaries
        BuildAudioDictionaries();
        
        // Set volumes
        SetBGMVolume(bgmVolume);
        SetSFXVolume(sfxVolume);
    }
    
    private void BuildAudioDictionaries()
    {
        // Build BGM dictionary
        bgmDictionary.Clear();
        if (bgmClips != null)
        {
            foreach (var clip in bgmClips)
            {
                if (clip != null && !bgmDictionary.ContainsKey(clip.name))
                {
                    bgmDictionary.Add(clip.name, clip);
                }
            }
        }
        
        // Build SFX dictionary
        sfxDictionary.Clear();
        if (sfxClips != null)
        {
            foreach (var clip in sfxClips)
            {
                if (clip != null && !sfxDictionary.ContainsKey(clip.name))
                {
                    sfxDictionary.Add(clip.name, clip);
                }
            }
        }
    }
    
    #region BGM Methods
    /// <summary>
    /// Play BGM by name
    /// </summary>
    public void PlayBGM(string bgmName, bool loop = true)
    {
        if (bgmDictionary.TryGetValue(bgmName, out AudioClip clip))
        {
            PlayBGM(clip, loop);
        }
        else
        {
            Debug.LogWarning($"BGM '{bgmName}' not found!");
        }
    }
    
    /// <summary>
    /// Play BGM by AudioClip
    /// </summary>
    public void PlayBGM(AudioClip clip, bool loop = true)
    {
        if (clip == null)
        {
            Debug.LogWarning("BGM clip is null!");
            return;
        }
        
        bgmSource.clip = clip;
        bgmSource.loop = loop;
        bgmSource.Play();
    }
    
    /// <summary>
    /// Stop BGM
    /// </summary>
    public void StopBGM()
    {
        bgmSource.Stop();
    }
    
    /// <summary>
    /// Pause BGM
    /// </summary>
    public void PauseBGM()
    {
        bgmSource.Pause();
    }
    
    /// <summary>
    /// Resume BGM
    /// </summary>
    public void ResumeBGM()
    {
        bgmSource.UnPause();
    }
    
    /// <summary>
    /// Set BGM volume (0-1)
    /// </summary>
    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        bgmSource.volume = bgmVolume;
    }
    
    /// <summary>
    /// Fade BGM volume
    /// </summary>
    public void FadeBGM(float targetVolume, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(FadeCoroutine(bgmSource, targetVolume, duration));
    }
    
    private System.Collections.IEnumerator FadeCoroutine(AudioSource source, float targetVolume, float duration)
    {
        float startVolume = source.volume;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);
            yield return null;
        }
        
        source.volume = targetVolume;
    }
    #endregion
    
    #region SFX Methods
    /// <summary>
    /// Play SFX by name
    /// </summary>
    public void PlaySFX(string sfxName, float volumeScale = 1f)
    {
        if (sfxDictionary.TryGetValue(sfxName, out AudioClip clip))
        {
            PlaySFX(clip, volumeScale);
        }
        else
        {
            Debug.LogWarning($"SFX '{sfxName}' not found!");
        }
    }
    
    /// <summary>
    /// Play SFX by AudioClip
    /// </summary>
    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null)
        {
            Debug.LogWarning("SFX clip is null!");
            return;
        }
        
        // Find available channel
        AudioSource channel = GetAvailableChannel();
        if (channel != null)
        {
            channel.volume = sfxVolume * volumeScale;
            channel.PlayOneShot(clip);
        }
        else
        {
            // Fallback to main SFX source
            sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
        }
    }
    
    /// <summary>
    /// Play SFX at position (3D sound)
    /// </summary>
    public void PlaySFXAtPosition(string sfxName, Vector3 position, float volumeScale = 1f)
    {
        if (sfxDictionary.TryGetValue(sfxName, out AudioClip clip))
        {
            AudioSource.PlayClipAtPoint(clip, position, sfxVolume * volumeScale);
        }
        else
        {
            Debug.LogWarning($"SFX '{sfxName}' not found!");
        }
    }
    
    /// <summary>
    /// Stop all SFX
    /// </summary>
    public void StopAllSFX()
    {
        sfxSource.Stop();
        foreach (var channel in sfxChannels)
        {
            channel.Stop();
        }
    }
    
    /// <summary>
    /// Set SFX volume (0-1)
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        sfxSource.volume = sfxVolume;
        
        foreach (var channel in sfxChannels)
        {
            channel.volume = sfxVolume;
        }
    }
    
    private AudioSource GetAvailableChannel()
    {
        foreach (var channel in sfxChannels)
        {
            if (!channel.isPlaying)
            {
                return channel;
            }
        }
        return null;
    }
    #endregion
}
