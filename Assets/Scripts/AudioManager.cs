using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sources")]
    public AudioSource musicSource;     // for background music (looped)
    public AudioSource sfxSourcePrefab; // prefab/mobile pool for SFX

    [Header("Mixer")]
    public AudioMixer audioMixer;       // (optional) assign an AudioMixer

    // preload clips in inspector (or load from Resources)
    public AudioClip jumpClip;
    public AudioClip enemyDefeatClip;
    public AudioClip asteroidClip;
    public AudioClip pickupClip;
    public AudioClip damageClip;
    public AudioClip musicClip;

    private List<AudioSource> sfxPool = new List<AudioSource>();
    private int poolSize = 8;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }

        if (musicSource == null)
        {
            GameObject go = new GameObject("MusicSource");
            go.transform.parent = transform;
            musicSource = go.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.spatialBlend = 0f; // 2D music
        }

        // create sfx pool
        for (int i = 0; i < poolSize; i++)
        {
            var sgo = Instantiate(sfxSourcePrefab, transform);
            var src = sgo.GetComponent<AudioSource>();
            src.playOnAwake = false;
            sfxPool.Add(src);
        }
    }

    // Simple helper to play a clip (2D)
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        AudioSource free = sfxPool.Find(s => !s.isPlaying);
        if (free == null) free = sfxPool[0]; // fallback
        free.PlayOneShot(clip, volume);
    }

    // Play music clip looped
    public void PlayMusic(AudioClip clip, float volume = 0.5f)
    {
        if (clip == null) { StopMusic(); return; }
        musicSource.clip = clip;
        musicSource.volume = volume;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic() => musicSource.Stop();
    public void SetMusicVolume(float v) => musicSource.volume = v;
    public void SetSFXVolume(float v)
    {
        foreach (var s in sfxPool) s.volume = v;
    }

    // convenience wrappers
    public void PlayJump() => PlaySFX(jumpClip);
    public void PlayEnemyDefeat() => PlaySFX(enemyDefeatClip);
    public void PlayAsteroid() => PlaySFX(asteroidClip);
    public void PlayPickup() => PlaySFX(pickupClip);
    public void PlayDamage() => PlaySFX(damageClip);
}
