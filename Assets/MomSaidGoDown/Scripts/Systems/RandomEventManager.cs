using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Controlled random events. Events are only fired when a handler says it can run safely
    /// (e.g. a product only goes out of stock if an alternative exists), so the main objectives
    /// always stay achievable.
    /// </summary>
    public class RandomEventManager : MonoBehaviour
    {
        public static RandomEventManager Instance { get; private set; }
        public float firstDelayMin = 25f, firstDelayMax = 40f, gapMin = 28f, gapMax = 45f;
        public bool autoSchedule = true;

        readonly List<RandomEventDefinition> _pool = new List<RandomEventDefinition>();
        readonly HashSet<string> _fired = new HashSet<string>();
        readonly Dictionary<RandomEventType, Func<RandomEventDefinition, bool>> _handlers = new Dictionary<RandomEventType, Func<RandomEventDefinition, bool>>();
        float _next;
        public bool PowerOut { get; private set; }
        public readonly List<string> FiredLog = new List<string>();

        void Awake()
        {
            Instance = this;
            Register(RandomEventType.PowerOutage, d => { if (PowerOut) return false; StartCoroutine(Outage(d)); return true; });
        }

        public void Init(LevelConfig cfg)
        {
            _pool.Clear();
            foreach (var id in cfg.randomEvents)
            {
                var d = ContentDatabase.Event(id);
                if (d != null) _pool.Add(d);
            }
            _next = UnityEngine.Random.Range(firstDelayMin, firstDelayMax) * Difficulty.EventGapMul;
        }

        public void Register(RandomEventType t, Func<RandomEventDefinition, bool> handler) => _handlers[t] = handler;

        void Update()
        {
            if (!autoSchedule || _pool.Count == 0) return;
            if (LevelManager.Instance == null || LevelManager.Instance.Finished) return;
            if (DialogueManager.Instance != null && DialogueManager.Instance.IsActive) return;
            if (UIManager.Instance != null && UIManager.Instance.ModalOpen) return;
            _next -= Time.deltaTime;
            if (_next > 0f) return;
            _next = UnityEngine.Random.Range(gapMin, gapMax) * Difficulty.EventGapMul;
            TryRandom();
        }

        public bool TryRandom()
        {
            var candidates = _pool.Where(d => !(d.oneShot && _fired.Contains(d.id)) && _handlers.ContainsKey(d.type) && d.weight > 0f).ToList();
            while (candidates.Count > 0)
            {
                float total = candidates.Sum(c => c.weight);
                float r = UnityEngine.Random.value * total;
                RandomEventDefinition pick = candidates[0];
                foreach (var c in candidates) { r -= c.weight; if (r <= 0f) { pick = c; break; } }
                if (Fire(pick)) return true;
                candidates.Remove(pick);
            }
            return false;
        }

        public bool Trigger(string id)
        {
            var d = _pool.FirstOrDefault(x => x.id == id) ?? ContentDatabase.Event(id);
            return d != null && Fire(d);
        }

        bool Fire(RandomEventDefinition d)
        {
            if (d.oneShot && _fired.Contains(d.id)) return false;
            if (!_handlers.TryGetValue(d.type, out var h)) return false;
            if (!h(d)) return false;
            _fired.Add(d.id);
            FiredLog.Add(d.id);
            GameEvents.Raise("random:" + d.id);
            UIManager.Instance?.ShowEventBanner(d.titleAr, d.descriptionAr);
            return true;
        }

        IEnumerator Outage(RandomEventDefinition d)
        {
            PowerOut = true;
            AudioManager.Play("clunk", 0.6f);
            var lights = FindObjectsByType<Light>().Where(l => l.type != LightType.Directional).ToList();
            var saved = lights.Select(l => l.intensity).ToList();
            var emissive = FindObjectsByType<Renderer>().Where(r => r.sharedMaterial != null && r.sharedMaterial.IsKeywordEnabled("_EMISSION") && r.GetComponentInParent<TrafficMover>() == null).ToList();
            foreach (var r in emissive) r.enabled = false;
            float amb = RenderSettings.ambientIntensity;
            var sun = FindObjectsByType<Light>().FirstOrDefault(l => l.type == LightType.Directional);
            float sunI = sun != null ? sun.intensity : 0f;
            bool indoor = LevelManager.Instance != null && LevelManager.Instance.indoor;
            foreach (var l in lights) l.intensity = 0f;
            RenderSettings.ambientIntensity = amb * (indoor ? 0.35f : 0.8f);
            if (sun != null && indoor) sun.intensity = sunI * 0.4f;
            GameEvents.Raise("power_out");
            // flashlight so the player can still see
            Light torch = null;
            if (indoor && PlayerController.Instance != null)
            {
                var go = new GameObject("PhoneFlashlight");
                go.transform.SetParent(PlayerController.Instance.transform, false);
                go.transform.localPosition = new Vector3(0.2f, 1.4f, 0.3f);
                torch = go.AddComponent<Light>();
                torch.type = LightType.Spot; torch.spotAngle = 70f; torch.range = 14f; torch.intensity = 6f; torch.color = new Color(1f, 0.97f, 0.9f);
                UIManager.Toast("شغّلت كشاف الموبايل.", UIKit.Teal);
            }
            yield return new WaitForSeconds(9f);
            for (int i = 0; i < lights.Count; i++) if (lights[i] != null) lights[i].intensity = saved[i];
            foreach (var r in emissive) if (r != null) r.enabled = true;
            RenderSettings.ambientIntensity = amb;
            if (sun != null) sun.intensity = sunI;
            if (torch != null) Destroy(torch.gameObject);
            PowerOut = false;
            AudioManager.Play("ding", 0.5f);
            UIManager.Toast("النور رجع! الحمد لله.", UIKit.Green);
            GameEvents.Raise("power_on");
        }
    }
}
