using UnityEngine;
using System.Collections.Generic;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource; 
    public AudioSource sfxSource;   

    [Header("Music Clips")]
    public List<AudioClip> musicClips; // danh sách nhạc nền

    [Header("SFX Clips")]
    public List<AudioClip> sfxClips;   // danh sách SFX

    private Dictionary<string, AudioClip> musicDict;
    private Dictionary<string, AudioClip> sfxDict;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitDictionaries();

            musicSource.volume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
            sfxSource.volume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitDictionaries()
    {
        musicDict = new Dictionary<string, AudioClip>();
        foreach (AudioClip clip in musicClips)
        {
            if (clip != null && !musicDict.ContainsKey(clip.name))
                musicDict.Add(clip.name, clip);
        }

        sfxDict = new Dictionary<string, AudioClip>();
        foreach (AudioClip clip in sfxClips)
        {
            if (clip != null && !sfxDict.ContainsKey(clip.name))
                sfxDict.Add(clip.name, clip);
        }
    }

    // ================== MUSIC ==================
    public void PlayMusic(string name, bool loop = true)
    {
        if (musicDict.ContainsKey(name))
        {
            musicSource.clip = musicDict[name];
            musicSource.loop = loop;
            musicSource.Play();
        }
        else
        {
            Debug.LogWarning("Music not found: " + name);
        }
    }

    public void StopMusic(string name)
    {
        if (musicSource.clip != null && musicSource.clip.name == name)
        {
            musicSource.Stop();
        }
    }

    // ================== SFX ==================
    public void PlaySFX(string name)
    {
        if (sfxDict.ContainsKey(name))
        {
            sfxSource.PlayOneShot(sfxDict[name]);
        }
        else
        {
            Debug.LogWarning("SFX not found: " + name);
        }
    }

    // ================== VOLUME ==================
    public void SetMusicVolume(float value)
    {
        musicSource.volume = value;
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        sfxSource.volume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);
    }
}
