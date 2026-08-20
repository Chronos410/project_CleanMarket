using System.Collections;
using UnityEngine;

namespace CleanMarket.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        private AudioSource sfxSource;
        private AudioSource playerSfxSource;
        private AudioSource walkingSource;

        [Header("Volume Settings")]
        private float masterVolume = 1.0f;
        private float sfxVolume = 1.0f;
        private float playerVolume = 1.0f;

        public float MasterVolume => masterVolume;
        public float SFXVolume => sfxVolume;
        public float PlayerVolume => playerVolume;

        private const string PREF_MASTER_VOL = "MasterVolume";
        private const string PREF_SFX_VOL = "SFXVolume";
        private const string PREF_PLAYER_VOL = "PlayerVolume";

        [Header("Audio Clips")]
        [SerializeField] private AudioClip buttonClickClip;
        [SerializeField] private AudioClip buttonHoverClip;
        [SerializeField] private AudioClip grabItemClip;
        [SerializeField] private AudioClip itemFailClip;
        [SerializeField] private AudioClip itemSuccessClip;
        [SerializeField] private AudioClip skillPointClip;
        [SerializeField] private AudioClip titleGameStartClip;
        [SerializeField] private AudioClip walkingClip;
        [SerializeField] private AudioClip jumpClip;
        [SerializeField] private AudioClip jumpLandingClip;

        private bool isSkillPointSoundDebounced = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadVolumesFromPrefs();
            SetupAudioSources();
            LoadAudioClips();
        }

        private void LoadVolumesFromPrefs()
        {
            masterVolume = PlayerPrefs.GetFloat(PREF_MASTER_VOL, 1.0f);
            sfxVolume = PlayerPrefs.GetFloat(PREF_SFX_VOL, 1.0f);
            playerVolume = PlayerPrefs.GetFloat(PREF_PLAYER_VOL, 1.0f);
        }

        private void SetupAudioSources()
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;

            playerSfxSource = gameObject.AddComponent<AudioSource>();
            playerSfxSource.playOnAwake = false;

            walkingSource = gameObject.AddComponent<AudioSource>();
            walkingSource.playOnAwake = false;
            walkingSource.loop = true;

            UpdateAudioSourceVolumes();
        }

        public void SetMasterVolume(float vol)
        {
            masterVolume = Mathf.Clamp01(vol);
            PlayerPrefs.SetFloat(PREF_MASTER_VOL, masterVolume);
            PlayerPrefs.Save();
            UpdateAudioSourceVolumes();
        }

        public void SetSFXVolume(float vol)
        {
            sfxVolume = Mathf.Clamp01(vol);
            PlayerPrefs.SetFloat(PREF_SFX_VOL, sfxVolume);
            PlayerPrefs.Save();
            UpdateAudioSourceVolumes();
        }

        public void SetPlayerVolume(float vol)
        {
            playerVolume = Mathf.Clamp01(vol);
            PlayerPrefs.SetFloat(PREF_PLAYER_VOL, playerVolume);
            PlayerPrefs.Save();
            UpdateAudioSourceVolumes();
        }

        private void UpdateAudioSourceVolumes()
        {
            if (sfxSource != null) sfxSource.volume = masterVolume * sfxVolume;
            if (playerSfxSource != null) playerSfxSource.volume = masterVolume * playerVolume;
            if (walkingSource != null) walkingSource.volume = masterVolume * playerVolume;
        }

        public void LoadAudioClips()
        {
            if (buttonClickClip == null) buttonClickClip = Resources.Load<AudioClip>("Sounds/ButtonClick");
            if (buttonHoverClip == null) buttonHoverClip = Resources.Load<AudioClip>("Sounds/ButtonOnMouse");
            if (grabItemClip == null) grabItemClip = Resources.Load<AudioClip>("Sounds/GrabItem");
            if (itemFailClip == null) itemFailClip = Resources.Load<AudioClip>("Sounds/ItemFail");
            if (itemSuccessClip == null) itemSuccessClip = Resources.Load<AudioClip>("Sounds/ItemSuccess");
            if (skillPointClip == null) skillPointClip = Resources.Load<AudioClip>("Sounds/SkillPointCollected");
            if (titleGameStartClip == null) titleGameStartClip = Resources.Load<AudioClip>("Sounds/TitileGameStart");
            if (walkingClip == null) walkingClip = Resources.Load<AudioClip>("Sounds/Walking");
            if (jumpClip == null) jumpClip = Resources.Load<AudioClip>("Sounds/Jump");
            if (jumpLandingClip == null) jumpLandingClip = Resources.Load<AudioClip>("Sounds/JumpLanding");

            if (walkingClip != null && walkingSource != null)
            {
                walkingSource.clip = walkingClip;
            }
        }

        public void PlayButtonClick()
        {
            PlaySFX(buttonClickClip);
        }

        public void PlayButtonHover()
        {
            PlaySFX(buttonHoverClip, 0.6f);
        }

        public void PlayGrabItem()
        {
            PlayPlayerSFX(grabItemClip);
        }

        public void PlayItemFail()
        {
            PlaySFX(itemFailClip);
        }

        public void PlayItemSuccess()
        {
            PlaySFX(itemSuccessClip);
        }

        public void PlayJump()
        {
            PlayPlayerSFX(jumpClip);
        }

        public void PlayJumpLanding()
        {
            PlayPlayerSFX(jumpLandingClip);
        }

        public void PlaySkillPointCollected()
        {
            if (isSkillPointSoundDebounced) return;
            StartCoroutine(DebounceSkillPointSoundCoroutine());
        }

        private IEnumerator DebounceSkillPointSoundCoroutine()
        {
            isSkillPointSoundDebounced = true;
            PlaySFX(skillPointClip);
            yield return new WaitForSeconds(0.25f);
            isSkillPointSoundDebounced = false;
        }

        public void PlayTitleGameStart()
        {
            PlaySFX(titleGameStartClip);
        }

        public void SetWalking(bool isWalking)
        {
            if (walkingSource == null || walkingClip == null) return;

            UpdateAudioSourceVolumes();

            if (isWalking)
            {
                if (!walkingSource.isPlaying)
                {
                    walkingSource.clip = walkingClip;
                    walkingSource.Play();
                }
            }
            else
            {
                if (walkingSource.isPlaying)
                {
                    walkingSource.Stop();
                }
            }
        }

        public void PlaySFX(AudioClip clip, float volumeScale = 1.0f)
        {
            if (clip == null) return;
            if (sfxSource == null) return;

            sfxSource.PlayOneShot(clip, masterVolume * sfxVolume * volumeScale);
        }

        public void PlayPlayerSFX(AudioClip clip, float volumeScale = 1.0f)
        {
            if (clip == null) return;
            if (playerSfxSource == null) return;

            playerSfxSource.PlayOneShot(clip, masterVolume * playerVolume * volumeScale);
        }

        public static void EnsureInstanceExists()
        {
            if (Instance == null)
            {
                GameObject obj = new GameObject("AudioManager");
                Instance = obj.AddComponent<AudioManager>();
            }
        }
    }
}
