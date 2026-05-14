using UnityEngine;
using System.Collections.Generic;

namespace HappyIsland.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        public AudioSource musicSource;
        public AudioSource sfxSource;
        public AudioSource ambientSource;

        [Header("Music Clips")]
        public AudioClip dayMusic;
        public AudioClip nightMusic;
        public AudioClip victoryMusic;
        public AudioClip gameOverMusic;

        [Header("SFX Clips")]
        public AudioClip gatherSound;
        public AudioClip craftSound;
        public AudioClip buildSound;
        public AudioClip eatSound;
        public AudioClip hitSound;
        public AudioClip deathSound;
        public AudioClip achievementSound;

        [Header("Ambient")]
        public AudioClip dayAmbience;
        public AudioClip nightAmbience;

        private Dictionary<string, AudioClip> sfxClips = new Dictionary<string, AudioClip>();

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeDictionary();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        void InitializeDictionary()
        {
            sfxClips["gather"] = gatherSound;
            sfxClips["craft"] = craftSound;
            sfxClips["build"] = buildSound;
            sfxClips["eat"] = eatSound;
            sfxClips["hit"] = hitSound;
            sfxClips["death"] = deathSound;
            sfxClips["achievement"] = achievementSound;
        }

        void Start()
        {
            // Subscribe to game events
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPhaseChanged += OnPhaseChanged;
                GameManager.Instance.OnGameWon += OnGameWon;
            }

            if (AchievementManager.Instance != null)
            {
                AchievementManager.Instance.OnAchievementUnlocked += OnAchievementUnlocked;
            }
        }

        void OnPhaseChanged(GamePhase phase)
        {
            switch (phase)
            {
                case GamePhase.Day:
                case GamePhase.Dawn:
                    PlayMusic(dayMusic);
                    PlayAmbient(dayAmbience);
                    break;
                case GamePhase.Dusk:
                case GamePhase.Night:
                    PlayMusic(nightMusic);
                    PlayAmbient(nightAmbience);
                    break;
            }
        }

        void OnGameWon()
        {
            PlayMusic(victoryMusic);
        }

        void OnAchievementUnlocked(Achievement achievement)
        {
            PlaySFX(achievementSound);
        }

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (clip == null || musicSource == null) return;

            if (musicSource.clip == clip && musicSource.isPlaying) return;

            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.Play();
        }

        public void PlaySFX(AudioClip clip, Vector3 position)
        {
            if (clip == null) return;
            
            // 3D audio
            AudioSource.PlayClipAtPoint(clip, position);
        }

        public void PlaySFX(string sfxName)
        {
            if (sfxClips.TryGetValue(sfxName, out AudioClip clip))
            {
                sfxSource?.PlayOneShot(clip);
            }
        }

        public void PlayAmbient(AudioClip clip)
        {
            if (clip == null || ambientSource == null) return;

            if (ambientSource.clip == clip && ambientSource.isPlaying) return;

            ambientSource.clip = clip;
            ambientSource.loop = true;
            ambientSource.Play();
        }

        public void SetMusicVolume(float volume)
        {
            if (musicSource != null)
                musicSource.volume = Mathf.Clamp01(volume);
        }

        public void SetSFXVolume(float volume)
        {
            if (sfxSource != null)
                sfxSource.volume = Mathf.Clamp01(volume);
        }
    }
}
