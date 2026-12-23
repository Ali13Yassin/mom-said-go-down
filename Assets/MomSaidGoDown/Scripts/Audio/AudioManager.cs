using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Music, ambience, UI/gameplay SFX and placeholder "voices". Clips are loaded from
    /// Resources/Audio/&lt;name&gt; (exported WAVs, replaceable) or synthesised on demand.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();
        AudioSource _music, _ambience, _sfx, _voice, _ring;
        AudioLowPassFilter _ambFilter;
        string _musicName, _ambName;
        float _ambBaseVol = 0.26f;
        readonly Stack<string> _musicStack = new Stack<string>();

        void Awake()
        {
            Instance = this;
            _music = NewSource("Music", true);
            _ambience = NewSource("Ambience", true);
            _ambFilter = _ambience.gameObject.AddComponent<AudioLowPassFilter>();
            _ambFilter.cutoffFrequency = 22000f;
            _sfx = NewSource("SFX", false);
            _voice = NewSource("Voice", false);
            _ring = NewSource("Ring", true);
            RefreshVolumes();
        }

        void Update()
        {
            if (_ambience == null || !_ambience.isPlaying || _ambFilter == null) return;
            var p = PlayerController.Instance;
            if (p == null) return;

            // Muffle & quiet street ambience inside the building (progressively more the higher you go!) and in indoor shops
            float y = p.transform.position.y;
            bool inShopRoom = p.transform.position.x > 450f;
            bool inBuilding = p.transform.position.z > -13.2f && p.transform.position.x > -14f && p.transform.position.x < 14f;
            float height01 = inShopRoom ? 0.92f : Mathf.Clamp01((y - 1.5f) / 16.5f);
            if (inBuilding) height01 = Mathf.Max(height01, 0.55f);

            float targetCutoff = Mathf.Lerp(22000f, 480f, Mathf.Pow(height01, 0.55f));
            float targetVol = _ambBaseVol * Mathf.Lerp(1.0f, 0.20f, height01);

            _ambFilter.cutoffFrequency = Mathf.Lerp(_ambFilter.cutoffFrequency, targetCutoff, Time.unscaledDeltaTime * 6f);
            _ambience.volume = Mathf.Lerp(_ambience.volume, targetVol, Time.unscaledDeltaTime * 6f);
        }

        AudioSource NewSource(string n, bool loop)
        {
            var go = new GameObject(n);
            go.transform.SetParent(transform);
            var s = go.AddComponent<AudioSource>();
            s.loop = loop; s.playOnAwake = false; s.spatialBlend = 0f;
            s.ignoreListenerPause = true;
            return s;
        }

        public static AudioClip Clip(string name)
        {
            if (Instance == null) return null;
            if (Instance._clips.TryGetValue(name, out var c) && c != null) return c;
            c = Resources.Load<AudioClip>("Audio/" + name);
            if (c == null) c = SoundSynth.CreateClip(name);
            Instance._clips[name] = c;
            return c;
        }

        public static void RefreshVolumes()
        {
            if (Instance == null) return;
            var s = SaveManager.Settings;
            Instance._music.volume = s.music * 0.28f;
            Instance._ambBaseVol = s.sfx * 0.26f;
            Instance._ambience.volume = Instance._ambBaseVol;
            Instance._sfx.volume = s.sfx;
            Instance._voice.volume = s.sfx * 0.75f;
            Instance._ring.volume = s.sfx * 0.35f;
        }

        static float SfxScale(string name)
        {
            switch (name)
            {
                case "hit":    return 0.42f;
                case "coin":   return 0.40f;
                case "notify": return 0.42f;
                case "ring":   return 0.38f;
                case "honk":   return 0.35f;
                default:       return 1f;
            }
        }

        public static void Play(string name, float volume = 1f, float pitch = 1f)
        {
            if (Instance == null) return;
            var c = Clip(name);
            if (c == null) return;
            Instance._sfx.pitch = pitch;
            Instance._sfx.PlayOneShot(c, volume * SfxScale(name));
        }

        public static void PlayAt(string name, Vector3 pos, float volume = 1f)
        {
            if (Instance == null) return;
            var c = Clip(name);
            if (c == null) return;
            var go = new GameObject("SFX_" + name);
            go.transform.position = pos;
            var s = go.AddComponent<AudioSource>();
            s.clip = c; s.spatialBlend = 0.85f; s.minDistance = 3f; s.maxDistance = 40f;
            s.volume = volume * SaveManager.Settings.sfx; s.Play();
            Destroy(go, c.length + 0.1f);
        }

        public static void Voice(bool mom)
        {
            if (Instance == null) return;
            var c = Clip(mom ? "momvoice" : "npcvoice");
            Instance._voice.Stop();
            Instance._voice.pitch = Random.Range(0.92f, 1.12f);
            Instance._voice.clip = c;
            Instance._voice.Play();
        }

        public static void Music(string name)
        {
            if (Instance == null || Instance._musicName == name) return;
            Instance._musicName = name;
            Instance.StartCoroutine(Instance.Crossfade(Instance._music, name, SaveManager.Settings.music * 0.28f));
        }

        /// <summary>
        /// Cohesive ambient-first audio: per-mode music swaps are intentionally disabled so the
        /// Cairo street ambience & diegetic 3D radios stay continuous and immersive.
        /// </summary>
        public static void PushMusic(string trackName) { }
        public static void PopMusic() { }

        /// <summary>Spawns a 3D spatial looping emitter (e.g. Ahwa radio or Wedding speaker) if Resources/Audio/&lt;clipName&gt; exists.</summary>
        public static AudioSource SpawnSpatialAmbience(string clipName, Vector3 pos, float maxDist = 26f, float volume = 0.75f, float startNormalized = 0f)
        {
            var clip = Resources.Load<AudioClip>("Audio/" + clipName);
            if (clip == null) return null;
            var go = new GameObject("SpatialAudio_" + clipName);
            go.transform.position = pos;
            var s = go.AddComponent<AudioSource>();
            s.clip = clip;
            s.loop = true;
            s.spatialBlend = 1f;
            s.rolloffMode = AudioRolloffMode.Linear;
            s.minDistance = 3.5f;
            s.maxDistance = maxDist;
            s.volume = volume * SaveManager.Settings.sfx;
            if (startNormalized > 0f && clip.length > 1f)
                s.time = Mathf.Clamp(clip.length * startNormalized, 0f, clip.length - 0.5f);
            s.Play();
            return s;
        }

        public static void Ambience(string name)
        {
            if (Instance == null || Instance._ambName == name) return;
            Instance._ambName = name;
            Instance._ambBaseVol = SaveManager.Settings.sfx * 0.26f;
            Instance.StartCoroutine(Instance.Crossfade(Instance._ambience, name, Instance._ambBaseVol));
        }

        IEnumerator Crossfade(AudioSource src, string name, float target)
        {
            float v0 = src.volume;
            for (float t = 0; t < 0.4f; t += Time.unscaledDeltaTime) { src.volume = Mathf.Lerp(v0, 0, t / 0.4f); yield return null; }
            src.Stop();
            if (string.IsNullOrEmpty(name)) yield break;
            src.clip = Clip(name);
            src.Play();
            for (float t = 0; t < 0.8f; t += Time.unscaledDeltaTime) { src.volume = Mathf.Lerp(0, target, t / 0.8f); yield return null; }
            src.volume = target;
        }

        public static void Ring(bool on)
        {
            if (Instance == null) return;
            if (on) { if (!Instance._ring.isPlaying) { Instance._ring.clip = Clip("ring"); Instance._ring.Play(); } }
            else Instance._ring.Stop();
        }
    }
}
