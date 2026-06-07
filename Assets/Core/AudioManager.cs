using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace PetCareGame
{
    /// <summary>
    /// Serializable pair (tag, volume) used for custom audio channels.
    /// </summary>
    [System.Serializable]
    public struct CustomAudioTag
    {
        public string tag;
        [Range(0, 1)] public float volume;
    }

    /// <summary>
    /// **Singleton** that centralises every sound in the game.<br/>
    /// • One‑shot SFX with a concurrency cap.<br/>
    /// • Looping clips (by tag) – start / stop.<br/>
    /// • Independent ambient + loading sources.<br/>
    /// • Per‑tag volume (Master / VFX / Ambient + custom).<br/>
    /// Sliders in the Settings menu should call <see cref="SetBuiltInVolume"/>
    /// or <see cref="SetCustomTagVolume"/>.
    /// </summary>
    public sealed class AudioManager : MonoBehaviour
    {
        #region Inspector — Sources --------------------------------------------

        [Header("Audio Sources")]
        [Tooltip("Primary source used for PlayOneShot (Master channel).")]
        public AudioSource masterAudioSource;
        public AudioSource ambientAudioSource;   // loops ambience
        public AudioSource loadingAudioSource;   // loops loading BGM

        #endregion

        #region Inspector — Volume --------------------------------------------

        [Header("Volume (0‑1)")]
        [Range(0, 1)] public float masterVolume = 1f;
        [Range(0, 1)] public float vfxVolume = 1f;
        [Range(0, 1)] public float ambienceVolume = 1f;

        [Tooltip("Developer‑defined tag volumes.")]
        public List<CustomAudioTag> customTagVolumes = new();

        #endregion

        #region Inspector — Limitations ---------------------------------------

        [Header("Limitations")]
        [Tooltip("0 = unlimited concurrent SFX")]
        public int maxConcurrentAudio = 10;

        #endregion

        /* ------------------------------------------------------------------ */

        public static AudioManager Singleton;

        private int currentAudioCount;
        private readonly Dictionary<string, AudioSource> loopDict = new(); // tag→source

        #region Unity Lifecycle -----------------------------------------------

        private void Awake()
        {
            if (Singleton == null)
            {
                Singleton = this;
                transform.SetParent(null);
                DontDestroyOnLoad(gameObject);

                ambientAudioSource.loop = true;
                masterVolume = PlayerPrefs.GetFloat("Audio_MasterVolume", 1f);
                vfxVolume = PlayerPrefs.GetFloat("Audio_VFXVolume", 1f);
                ambienceVolume = PlayerPrefs.GetFloat("Audio_AmbientVolume", 1f);

                // Apply volumes to audio sources
                if (masterAudioSource != null)
                    masterAudioSource.volume = masterVolume;
                if (ambientAudioSource != null)
                    ambientAudioSource.volume = ambienceVolume;
                if (loadingAudioSource != null)
                    loadingAudioSource.volume = vfxVolume;
            }
            else
            {
                Destroy(gameObject);
            }
        }


        #endregion

        #region One‑Shot / SFX -------------------------------------------------

        /// <summary>
        /// Plays an SFX (PlayOneShot) on <see cref="masterAudioSource"/>.
        /// Obeys <see cref="maxConcurrentAudio"/> and tag‑based volume.
        /// </summary>
        public void PlayAudio(AudioClip clip, string tag = "vfx")
        {
            if (!clip) return;

            if (maxConcurrentAudio > 0 && currentAudioCount >= maxConcurrentAudio)
            {
                Debug.Log("Audio limit reached. Skipping sound.");
                return;
            }

            masterAudioSource.volume = GetVolumeByTag(tag);
            masterAudioSource.PlayOneShot(clip);

            currentAudioCount++;
            StartCoroutine(RestoreCounter(clip.length));
        }

        #endregion

        #region Ambient / Loading Loops ----------------------------------------

        /// <summary>Loops an ambience track (independent source).</summary>
        public void PlayAmbientAudio(AudioClip clip, string tag = "ambient")
        {
            if (!clip) return;

            loadingAudioSource.Stop();
            ambientAudioSource.Stop();

            ambientAudioSource.clip = clip;
            ambientAudioSource.volume = GetVolumeByTag(tag);
            ambientAudioSource.Play();
        }

        /// <summary>Plays a loading‑screen BGM (independent of ambience).</summary>
        public void PlayLoadingMenu(AudioClip clip, string tag = "master")
        {
            if (!clip) return;

            ambientAudioSource.Stop();
            ambientAudioSource.clip = null;

            loadingAudioSource.volume = GetVolumeByTag(tag);
            loadingAudioSource.PlayOneShot(clip);
        }

        #endregion

        #region Generic Loop (by tag) ------------------------------------------

        /// <summary>
        /// Starts (or restarts) a looping clip associated with <paramref name="tag"/>.
        /// Multiple tags can loop simultaneously (e.g., "shower", "rain").
        /// </summary>
        public void StartLoop(AudioClip clip, string tag)
        {
            if (!clip) return;
            tag = tag.ToLowerInvariant();

            if (!loopDict.TryGetValue(tag, out AudioSource src) || src == null)
            {
                src = gameObject.AddComponent<AudioSource>();
                src.loop = true;
                loopDict[tag] = src;
            }

            src.clip = clip;
            src.volume = GetVolumeByTag(tag);
            src.Play();
        }

        /// <summary>Stops and removes the looping source of the given tag.</summary>
        public void StopLoop(string tag)
        {
            tag = tag.ToLowerInvariant();
            if (!loopDict.TryGetValue(tag, out AudioSource src) || src == null) return;

            src.Stop();
            Destroy(src);
            loopDict.Remove(tag);
        }

        #endregion

        #region Volume Helpers (for Settings menu) -----------------------------

        /// <summary>Returns the effective volume (0‑1) for a tag.</summary>
        public float GetVolumeByTag(string tag)
        {
            tag = tag.ToLowerInvariant();
            return tag switch
            {
                "master" => masterVolume,
                "vfx" => vfxVolume,
                "ambient" => ambienceVolume,
                _ => customTagVolumes.Find(t => t.tag == tag).volume
                              is float v && v > 0 ? v : masterVolume
            };
        }

        /// <summary>Sets built‑in channel volume (Master / VFX / Ambient), applies immediately, and saves to PlayerPrefs.</summary>
        public void SetBuiltInVolume(string tag, float value)
        {
            value = Mathf.Clamp01(value);
            switch (tag.ToLowerInvariant())
            {
                case "master":
                    masterVolume = value;
                    if (masterAudioSource != null)
                        masterAudioSource.volume = masterVolume;
                    PlayerPrefs.SetFloat("Audio_MasterVolume", masterVolume);
                    break;
                case "vfx":
                    vfxVolume = value;
                    if (loadingAudioSource != null)
                        loadingAudioSource.volume = vfxVolume;
                    PlayerPrefs.SetFloat("Audio_VFXVolume", vfxVolume);
                    break;
                case "ambient":
                    ambienceVolume = value;
                    if (ambientAudioSource != null)
                        ambientAudioSource.volume = ambienceVolume;
                    PlayerPrefs.SetFloat("Audio_AmbientVolume", ambienceVolume);
                    break;
            }
        }


        /// <summary>Adds or updates a custom tag volume.</summary>
        public void SetCustomTagVolume(string tag, float value)
        {
            value = Mathf.Clamp01(value);
            int idx = customTagVolumes.FindIndex(t => t.tag == tag);
            if (idx >= 0) customTagVolumes[idx] = new CustomAudioTag { tag = tag, volume = value };
            else customTagVolumes.Add(new CustomAudioTag { tag = tag, volume = value });
        }

        #endregion

        #region Global Stop -----------------------------------------------------

        public void StopAllAudioPlay()
        {
            masterAudioSource.Stop();
            ambientAudioSource.Stop();
            loadingAudioSource.Stop();

            foreach (var kv in loopDict)
                if (kv.Value) kv.Value.Stop();
            loopDict.Clear();

            currentAudioCount = 0;
        }

        public void StopLoadingAudioPlay() => loadingAudioSource.Stop();

        #endregion

        #region Internals -------------------------------------------------------

        private IEnumerator RestoreCounter(float clipLen)
        {
            yield return new WaitForSeconds(clipLen);
            currentAudioCount = Mathf.Max(0, currentAudioCount - 1);
        }

        #endregion
    }
}
