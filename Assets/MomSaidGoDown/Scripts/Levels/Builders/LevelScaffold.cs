using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MomGame
{
    /// <summary>
    /// Shared scene setup: sun, sky, ambient light, fog, post-processing volume, camera rig,
    /// player and the LevelManager + director. Prefab/asset persistence is injected by the editor.
    /// </summary>
    public static class LevelScaffold
    {
        /// <summary>Editor hook: (prefabName, build) => instance (saved/connected as prefab).</summary>
        public static Func<string, Func<GameObject>, GameObject> PrefabHook;
        /// <summary>Editor hook: persist a VolumeProfile asset.</summary>
        public static Func<VolumeProfile, string, VolumeProfile> ProfileHook;

        public static GameObject Spawn(string prefabName, Func<GameObject> build)
        {
            if (PrefabHook != null && !string.IsNullOrEmpty(prefabName)) return PrefabHook(prefabName, build);
            return build();
        }

        public struct Look
        {
            public Color sun; public float sunIntensity; public Vector3 sunEuler;
            public Color sky, equator, ground; public Color fog; public float fogDensity;
            public float saturation, contrast, bloom, exposure;
            public Color skyTint;
        }

        public static Look Daylight => new Look
        {
            sun = Pal.H("#FFE2B0"), sunIntensity = 1.6f, sunEuler = new Vector3(42, -35, 0),
            sky = Pal.H("#9CC9E6"), equator = Pal.H("#E9CFA2"), ground = Pal.H("#7A5A3E"),
            fog = Pal.H("#E8D2AC"), fogDensity = 0.006f, saturation = 18, contrast = 10, bloom = 0.55f, exposure = 0.1f,
            skyTint = Pal.H("#7FB2D9")
        };

        public static Look Interior => new Look
        {
            sun = Pal.H("#FFD9A0"), sunIntensity = 1.2f, sunEuler = new Vector3(35, -60, 0),
            sky = Pal.H("#C9B79A"), equator = Pal.H("#B89A76"), ground = Pal.H("#5E4632"),
            fog = Pal.H("#D9C29A"), fogDensity = 0.004f, saturation = 15, contrast = 8, bloom = 0.65f, exposure = 0.25f,
            skyTint = Pal.H("#88B4D4")
        };

        public static void Environment(Transform root, Look look, string profileName)
        {
            var sunGo = new GameObject("Sun");
            sunGo.transform.SetParent(root, false);
            sunGo.transform.rotation = Quaternion.Euler(look.sunEuler);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional; sun.color = look.sun; sun.intensity = look.sunIntensity;
            sun.shadows = LightShadows.Soft; sun.shadowStrength = 0.75f; sun.shadowBias = 0.04f; sun.shadowNormalBias = 0.35f;
            RenderSettings.sun = sun;

            var sky = new Material(Shader.Find("Skybox/Procedural")) { name = "Sky_" + profileName };
            sky.SetFloat("_SunSize", 0.05f);
            sky.SetFloat("_AtmosphereThickness", 0.75f);
            sky.SetColor("_SkyTint", look.skyTint);
            sky.SetColor("_GroundColor", Pal.H("#B59C7A"));
            sky.SetFloat("_Exposure", 1.25f);
            if (MaterialLibrary.SaveMaterialHook != null) sky = MaterialLibrary.SaveMaterialHook(sky, "Sky_" + profileName);
            RenderSettings.skybox = sky;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = look.sky;
            RenderSettings.ambientEquatorColor = look.equator;
            RenderSettings.ambientGroundColor = look.ground;
            RenderSettings.ambientIntensity = 1f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = look.fog;
            RenderSettings.fogDensity = look.fogDensity;
            RenderSettings.reflectionIntensity = 0.6f;

            var volGo = new GameObject("PostProcessing");
            volGo.transform.SetParent(root, false);
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true; vol.priority = 1;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "PP_" + profileName;
            var bloom = profile.Add<Bloom>(true);
            bloom.intensity.Override(look.bloom); bloom.threshold.Override(1.05f); bloom.scatter.Override(0.65f);
            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.Neutral);
            var ca = profile.Add<ColorAdjustments>(true);
            ca.saturation.Override(look.saturation); ca.contrast.Override(look.contrast); ca.postExposure.Override(look.exposure);
            ca.colorFilter.Override(Pal.H("#FFF4E6"));
            var vig = profile.Add<Vignette>(true);
            vig.intensity.Override(0.22f); vig.smoothness.Override(0.45f); vig.color.Override(Pal.H("#3B2418"));
            var wb = profile.Add<WhiteBalance>(true);
            wb.temperature.Override(8f);
            if (ProfileHook != null) profile = ProfileHook(profile, "PP_" + profileName);
            vol.sharedProfile = profile;
        }

        public static Camera CameraRig(Transform root, Transform target)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(root, false);
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 58f; cam.nearClipPlane = 0.08f; cam.farClipPlane = 400f;
            camGo.AddComponent<AudioListener>();
            var data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            var cc = camGo.AddComponent<CameraController>();
            cc.target = target;
            if (target != null)
            {
                camGo.transform.position = target.position + target.rotation * new Vector3(0, 2.2f, -4f);
                camGo.transform.LookAt(target.position + Vector3.up * 1.4f);
            }
            return cam;
        }

        public static PlayerController Player(Transform root, Vector3 pos, float yaw)
        {
            var go = Spawn("Player", () =>
            {
                var p = new GameObject("Player");
                var body = CharacterBuilder.Build("Body", CharacterBuilder.PlayerStyle());
                body.transform.SetParent(p.transform, false);
                var cc = p.AddComponent<CharacterController>();
                cc.height = 1.8f; cc.radius = 0.32f; cc.center = new Vector3(0, 0.92f, 0); cc.stepOffset = 0.35f; cc.slopeLimit = 50f; cc.skinWidth = 0.04f;
                var pc = p.AddComponent<PlayerController>();
                pc.rig = body.GetComponent<CharacterRig>();
                p.AddComponent<PlayerInteraction>();
                p.AddComponent<CarryVisual>().rig = pc.rig;
                WorldKit.SetLayerRecursive(p, 2);
                return p;
            });
            go.name = "Player";
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0, yaw, 0);
            return go.GetComponent<PlayerController>();
        }

        public static LevelManager Manager<TDirector>(Transform root, int level, Vector3 spawn, float yaw, bool indoor, string ambience) where TDirector : LevelDirector
        {
            var go = new GameObject("LevelManager");
            go.transform.SetParent(root, false);
            var lm = go.AddComponent<LevelManager>();
            lm.levelIndex = level; lm.indoor = indoor; lm.ambience = ambience;
            var sp = new GameObject("PlayerSpawn");
            sp.transform.SetParent(go.transform, false);
            sp.transform.position = spawn;
            sp.transform.rotation = Quaternion.Euler(0, yaw, 0);
            lm.playerSpawn = sp.transform;
            lm.director = go.AddComponent<TDirector>();
            return lm;
        }

        /// <summary>Character NPC with controller + interaction.</summary>
        public static NPCController NPC(Transform parent, string prefabName, Func<CharacterStyle> style, string displayName, Vector3 pos, float yaw,
            string id, string dialogueId = null, string[] barks = null, bool mom = false, NPCMode mode = NPCMode.Idle, bool interactable = true)
        {
            var go = Spawn(prefabName, () => CharacterBuilder.Build(prefabName ?? "Pedestrian", style()));
            go.name = "NPC_" + id;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0, yaw, 0);
            var col = go.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0, 0.9f, 0); col.height = 1.8f; col.radius = 0.35f;
            var npc = go.AddComponent<NPCController>();
            npc.rig = go.GetComponent<CharacterRig>();
            npc.mode = mode;
            if (interactable)
            {
                var ni = go.AddComponent<NPCInteraction>();
                ni.id = id; ni.npcName = displayName; ni.dialogueId = dialogueId; ni.barks = barks; ni.isMom = mom; ni.npc = npc;
                ni.focusOffset = new Vector3(0, 1.2f, 0);
            }
            return npc;
        }
    }
}
