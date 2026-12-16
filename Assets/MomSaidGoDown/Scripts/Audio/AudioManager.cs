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
        string _musicName, _ambName;

        void Awake()
        {
            Instance = this;
            _music = NewSource("Music", true);
            _ambience = NewSource("Ambience", true);
            _sfx = NewSource("SFX", false);
            _voice = NewSource("Voice", false);
            _ring = NewSource("Ring", true);
            RefreshVolumes();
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
            Instance._music.volume = s.music * 0.6f;
            Instance._ambience.volume = s.sfx * 0.45f;
            Instance._sfx.volume = s.sfx;
            Instance._voice.volume = s.sfx * 0.8f;
            Instance._ring.volume = s.sfx * 0.8f;
        }

        public static void Play(string name, float volume = 1f, float pitch = 1f)
        {
            if (Instance == null) return;
            var c = Clip(name);
            if (c == null) return;
            Instance._sfx.pitch = pitch;
            Instance._sfx.PlayOneShot(c, volume);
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
            Instance.StartCoroutine(Instance.Crossfade(Instance._music, name, SaveManager.Settings.music * 0.6f));
        }

        public static void Ambience(string name)
        {
            if (Instance == null || Instance._ambName == name) return;
            Instance._ambName = name;
            Instance.StartCoroutine(Instance.Crossfade(Instance._ambience, name, SaveManager.Settings.sfx * 0.45f));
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
