using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace MomGame.EditorTools
{
    /// <summary>
    /// One-click generator for the whole game: ScriptableObject content, WAV audio, materials,
    /// textures, post-processing profiles, prefabs, the six scenes and build settings.
    /// Menu: Mom Said Go Down / ...   Batch: -executeMethod MomGame.EditorTools.ProjectBuilder.BatchBuildAll
    /// </summary>
    public static class ProjectBuilder
    {
        const string Root = "Assets/MomSaidGoDown";
        const string Gen = Root + "/Generated";
        const string Content = Root + "/Resources/Content";
        const string AudioDir = Root + "/Resources/Audio";
        const string MinigamesDir = Root + "/Resources/Minigames";
        const string FontsDir = Root + "/Resources/Fonts";
        const string ScenesDir = Root + "/Scenes";
        const string PrefabsDir = Root + "/Prefabs";
        public const string PlayerPath = "Builds/Windows/MomSaidGoDown.exe";
        public const string LinuxPlayerPath = "Builds/Linux/MomSaidGoDown.x86_64";
        public const string WebGLPlayerPath = "Builds/WebGL";

        [MenuItem("Mom Said Go Down/1. Build Everything (content, audio, prefabs, scenes)", priority = 1)]
        public static void BuildAll()
        {
            try
            {
                EditorUtility.DisplayProgressBar("Mom Said Go Down", "Preparing folders", 0f);
                Prepare();
                EditorUtility.DisplayProgressBar("Mom Said Go Down", "Content assets", 0.1f);
                BuildContent();
                EditorUtility.DisplayProgressBar("Mom Said Go Down", "Audio", 0.2f);
                BuildAudio();
                InstallHooks();
                string[] names = { GameContent.SceneNames[0], GameContent.SceneNames[1] };
                Action[] builders =
                {
                    MainMenuBuilder.Build,
                    SandboxBuilder.Build,
                };
                var scenes = new List<EditorBuildSettingsScene>();
                for (int i = 0; i < names.Length; i++)
                {
                    EditorUtility.DisplayProgressBar("Mom Said Go Down", "Scene " + names[i], 0.3f + 0.6f * i / names.Length);
                    var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                    builders[i]();
                    MarkStatic();
                    string path = ScenesDir + "/" + names[i] + ".unity";
                    EditorSceneManager.SaveScene(scene, path);
                    scenes.Add(new EditorBuildSettingsScene(path, true));
                    Debug.Log("[Builder] Saved scene " + path);
                }
                EditorBuildSettings.scenes = scenes.ToArray();
                ConfigurePlayer();
                ConfigureRendering();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                EditorSceneManager.OpenScene(ScenesDir + "/" + names[0] + ".unity");
                Debug.Log("[Builder] BUILD ALL DONE");
            }
            finally
            {
                RemoveHooks();
                EditorUtility.ClearProgressBar();
            }
        }

        [MenuItem("Mom Said Go Down/2. Build Windows Player", priority = 2)]
        public static bool BuildPlayer()
        {
            var opts = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = PlayerPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("[Builder] Player build: " + report.summary.result + " errors=" + report.summary.totalErrors + " size=" + report.summary.totalSize);
            return report.summary.result == BuildResult.Succeeded;
        }

        [MenuItem("Mom Said Go Down/3. Build Linux Player", priority = 3)]
        public static bool BuildLinuxPlayer()
        {
            var opts = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = LinuxPlayerPath,
                target = BuildTarget.StandaloneLinux64,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("[Builder] Linux Player build: " + report.summary.result + " errors=" + report.summary.totalErrors + " size=" + report.summary.totalSize);
            return report.summary.result == BuildResult.Succeeded;
        }

        [MenuItem("Mom Said Go Down/4. Build WebGL Player", priority = 4)]
        public static bool BuildWebGL()
        {
            PlayerSettings.WebGL.decompressionFallback = true;
            var opts = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = WebGLPlayerPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("[Builder] WebGL build: " + report.summary.result + " errors=" + report.summary.totalErrors + " size=" + report.summary.totalSize);
            return report.summary.result == BuildResult.Succeeded;
        }

        [MenuItem("Mom Said Go Down/Open Main Menu Scene", priority = 20)]
        public static void OpenMenu() => EditorSceneManager.OpenScene(ScenesDir + "/MainMenu.unity");

        [MenuItem("Mom Said Go Down/Open Sharea Al-Mahatta Sandbox", priority = 21)]
        public static void OpenSandbox() => EditorSceneManager.OpenScene(ScenesDir + "/ShareaAlMahatta.unity");

        public static void BatchBuildAll()
        {
            try { BuildAll(); EditorApplication.Exit(0); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        public static void BatchBuildAllAndPlayer()
        {
            try
            {
                BuildAll();
                bool ok = BuildPlayer();
                EditorApplication.Exit(ok ? 0 : 2);
            }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        public static void BatchBuildPlayerOnly()
        {
            try { EditorApplication.Exit(BuildPlayer() ? 0 : 2); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        public static void BatchBuildWebGL()
        {
            try { EditorApplication.Exit(BuildWebGL() ? 0 : 2); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        // ------------------------------------------------------------------ steps
        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        static void Prepare()
        {
            // regenerate generated folders from scratch (scripts, Resources/Audio, Resources/Minigames and Resources/Fonts are never touched)
            foreach (var p in new[] { Gen, Content, PrefabsDir })
                if (AssetDatabase.IsValidFolder(p)) AssetDatabase.DeleteAsset(p);
            foreach (var p in new[] { Gen + "/Materials", Gen + "/Textures", Gen + "/Profiles", Content + "/Products", Content + "/Dialogues",
                                      Content + "/Calls", Content + "/Levels", Content + "/Events", AudioDir, MinigamesDir, FontsDir, ScenesDir, PrefabsDir })
                EnsureFolder(p);
            MaterialLibrary.ClearCache();
        }

        static void BuildContent()
        {
            var s = GameContent.CreateAll();
            foreach (var x in s.products) AssetDatabase.CreateAsset(x, $"{Content}/Products/{x.name}.asset");
            foreach (var x in s.dialogues) AssetDatabase.CreateAsset(x, $"{Content}/Dialogues/{x.name}.asset");
            foreach (var x in s.calls) AssetDatabase.CreateAsset(x, $"{Content}/Calls/{x.name}.asset");
            foreach (var x in s.levels) AssetDatabase.CreateAsset(x, $"{Content}/Levels/{x.name}.asset");
            foreach (var x in s.events) AssetDatabase.CreateAsset(x, $"{Content}/Events/{x.name}.asset");
            AssetDatabase.SaveAssets();
        }

        static void BuildAudio()
        {
            // Preserve any user-supplied .mp3, .ogg, or .wav real street audio / copyrighted music!
            foreach (var n in SoundSynth.AllClipNames)
            {
                string wav = $"{AudioDir}/{n}.wav";
                string mp3 = $"{AudioDir}/{n}.mp3";
                string ogg = $"{AudioDir}/{n}.ogg";
                if (File.Exists(mp3) || File.Exists(ogg))
                {
                    // Remove old procedural WAV placeholder so Resources.Load picks the real track cleanly
                    if (File.Exists(wav)) AssetDatabase.DeleteAsset(wav);
                    continue;
                }
                if (File.Exists(wav)) continue;
                File.WriteAllBytes(wav, SoundSynth.ToWav(SoundSynth.Generate(n)));
            }
            AssetDatabase.Refresh();
            foreach (var n in SoundSynth.AllClipNames)
            {
                string clipPath = File.Exists($"{AudioDir}/{n}.mp3") ? $"{AudioDir}/{n}.mp3" :
                                  File.Exists($"{AudioDir}/{n}.ogg") ? $"{AudioDir}/{n}.ogg" : $"{AudioDir}/{n}.wav";
                var imp = AssetImporter.GetAtPath(clipPath) as AudioImporter;
                if (imp == null) continue;
                var st = imp.defaultSampleSettings;
                bool longClip = n.StartsWith("music") || n.StartsWith("amb");
                st.loadType = longClip ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
                st.compressionFormat = AudioCompressionFormat.Vorbis;
                st.quality = 0.6f;
                imp.defaultSampleSettings = st;
                imp.SaveAndReimport();
            }
        }

        static string Safe(string s)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s.Replace('#', '_');
        }

        static void InstallHooks()
        {
            MaterialLibrary.SaveMaterialHook = (m, key) =>
            {
                string path = $"{Gen}/Materials/{Safe(key)}.mat";
                var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (existing != null) return existing;
                AssetDatabase.CreateAsset(m, path);
                return m;
            };
            MaterialLibrary.SaveTextureHook = (t, key) =>
            {
                string path = $"{Gen}/Textures/{Safe(key)}.asset";
                var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (existing != null) return existing;
                AssetDatabase.CreateAsset(t, path);
                return t;
            };
            LevelScaffold.ProfileHook = (p, key) =>
            {
                string path = $"{Gen}/Profiles/{Safe(key)}.asset";
                var existing = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
                if (existing != null) AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(p, path);
                foreach (var c in p.components) { c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy; AssetDatabase.AddObjectToAsset(c, p); }
                return p;
            };
            LevelScaffold.PrefabHook = (name, build) =>
            {
                string path = $"{PrefabsDir}/{Safe(name)}.prefab";
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (asset != null) return (GameObject)PrefabUtility.InstantiatePrefab(asset);
                var go = build();
                PrefabUtility.SaveAsPrefabAssetAndConnect(go, path, InteractionMode.AutomatedAction);
                return go;
            };
        }

        static void RemoveHooks()
        {
            MaterialLibrary.SaveMaterialHook = null;
            MaterialLibrary.SaveTextureHook = null;
            LevelScaffold.ProfileHook = null;
            LevelScaffold.PrefabHook = null;
        }

        /// <summary>Static-batch the environment, except anything interactive or animated.</summary>
        static void MarkStatic()
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                var env = root.transform.Find("Environment");
                if (env != null) MarkRecursive(env.gameObject);
            }
        }

        static void MarkRecursive(GameObject go)
        {
            if (go.GetComponent<Interactable>() != null || go.GetComponent<Canvas>() != null) return;
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.ReflectionProbeStatic);
            foreach (Transform c in go.transform) MarkRecursive(c.gameObject);
        }

        /// <summary>Longer, smoother shadows and screen-space ambient occlusion on the PC renderer.</summary>
        static void ConfigureRendering()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:UniversalRenderPipelineAsset"))
            {
                var a = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(AssetDatabase.GUIDToAssetPath(guid));
                if (a == null || !AssetDatabase.GetAssetPath(a).StartsWith("Assets/") || a.name.Contains("Mobile")) continue;
                a.shadowDistance = 90f;
                a.shadowCascadeCount = 4;
                EditorUtility.SetDirty(a);
            }
            foreach (var guid in AssetDatabase.FindAssets("t:UniversalRendererData"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
                if (data == null || !path.StartsWith("Assets/") || data.name.Contains("Mobile")) continue;
                if (data.rendererFeatures.Any(f => f is ScreenSpaceAmbientOcclusion)) continue;
                var ssao = ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>();
                ssao.name = "ScreenSpaceAmbientOcclusion";
                AssetDatabase.AddObjectToAsset(ssao, data);
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ssao, out string _, out long localId);
                var so = new SerializedObject(data);
                var feats = so.FindProperty("m_RendererFeatures");
                var map = so.FindProperty("m_RendererFeatureMap");
                feats.arraySize++;
                feats.GetArrayElementAtIndex(feats.arraySize - 1).objectReferenceValue = ssao;
                map.arraySize++;
                map.GetArrayElementAtIndex(map.arraySize - 1).longValue = localId;
                so.ApplyModifiedPropertiesWithoutUndo();
                var sso = new SerializedObject(ssao);
                var intensity = sso.FindProperty("m_Settings.Intensity");
                if (intensity != null) intensity.floatValue = 1.6f;
                var radius = sso.FindProperty("m_Settings.Radius");
                if (radius != null) radius.floatValue = 0.4f;
                sso.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(data);
                Debug.Log("[Builder] Added SSAO to " + path);
            }
            AssetDatabase.SaveAssets();
        }

        static void ConfigurePlayer()
        {
            PlayerSettings.productName = "MOM SAID GO DOWN - أمك قالتلك انزل";
            PlayerSettings.companyName = "MomSaidGoDown";
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.visibleInBackground = true;
        }
    }
}
