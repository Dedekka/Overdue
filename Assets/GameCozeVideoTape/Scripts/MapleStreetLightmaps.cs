using System;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace Overdue.MapleCrossing
{
    // Baked externally so that Game's lightmapper can ignore the street.
    [ExecuteAlways, DisallowMultipleComponent, AddComponentMenu("Lighting/Maple Street Lightmaps")]
    public sealed class MapleStreetLightmaps : MonoBehaviour
    {
        [Serializable]
        public struct Atlas
        {
            public Texture2D color, direction, mask;
        }

        [Serializable]
        public struct Surface
        {
            public MeshRenderer renderer;
            public int index;
            public Vector4 scaleOffset;
        }

        [HideInInspector] public Atlas[] maps = Array.Empty<Atlas>();
        [HideInInspector] public Surface[] surfaces = Array.Empty<Surface>();
        [NonSerialized] int offset = -1;

        void OnEnable()
        {
            SceneManager.sceneLoaded += OnLoaded;
#if UNITY_EDITOR
            EditorApplication.update += CheckEditorLighting;
            EditorSceneManager.sceneOpened += OnEditorSceneOpened;
            EditorApplication.delayCall += Apply;
            Lightmapping.bakeCompleted += AfterBake;
            Lightmapping.bakeCancelled += AfterBake;
#endif
            if (Application.isPlaying) Apply();
        }

        void OnLoaded(Scene scene, LoadSceneMode mode) => Apply();
        void Start()
        {
            if (Application.isPlaying) Apply();
        }

#if UNITY_EDITOR
        double checkAfter;
        void OnEditorSceneOpened(Scene scene, OpenSceneMode mode) => checkAfter = 0;
        void AfterBake() => checkAfter = 0;

        // Game's LightingDataAsset can replace the atlas array after OnEnable or a script reload.
        // Check a renderer first, without polling or allocating a lightmap array in play mode.
        void CheckEditorLighting()
        {
            if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode ||
                EditorApplication.timeSinceStartup < checkAfter) return;
            checkAfter = EditorApplication.timeSinceStartup + 1;
            if (!this || maps.Length == 0 || !isActiveAndEnabled || !gameObject.scene.isLoaded ||
                EditorApplication.isUpdating || Lightmapping.isRunning || BuildPipeline.isBuildingPlayer) return;
            foreach (var s in surfaces)
            {
                if (!s.renderer) continue;
                if (offset < 0 || s.renderer.lightmapIndex != offset + s.index)
                    Apply();
                break;
            }
        }
#endif

        void OnDisable()
        {
            SceneManager.sceneLoaded -= OnLoaded;
#if UNITY_EDITOR
            EditorApplication.update -= CheckEditorLighting;
            EditorSceneManager.sceneOpened -= OnEditorSceneOpened;
            EditorApplication.delayCall -= Apply;
            Lightmapping.bakeCompleted -= AfterBake;
            Lightmapping.bakeCancelled -= AfterBake;
            if (Lightmapping.isRunning) return;
#endif
            if (offset < 0 || !gameObject.scene.isLoaded) return;
            var live = LightmapSettings.lightmaps;
            if (offset + maps.Length == live.Length && Match(live, offset))
            {
                foreach (var s in surfaces)
                    if (s.renderer && s.renderer.lightmapIndex == offset + s.index)
                        s.renderer.lightmapIndex = -1;
                Array.Resize(ref live, offset);
                LightmapSettings.lightmaps = live;
            }
            offset = -1;
        }

        bool Match(LightmapData[] data, int start)
        {
            if (maps.Length == 0 || start < 0 || start + maps.Length > data.Length) return false;
            for (int i = 0; i < maps.Length; i++)
            {
                var a = data[start+i];
                if (a == null || a.lightmapColor != maps[i].color ||
                    a.lightmapDir != maps[i].direction || a.shadowMask != maps[i].mask) return false;
            }
            return true;
        }

        [ContextMenu("Apply baked street lightmaps")]
        public void Apply()
        {
            if (!this || !isActiveAndEnabled || maps.Length == 0 || !gameObject.scene.isLoaded) return;
#if UNITY_EDITOR
            if (EditorSceneManager.IsPreviewScene(gameObject.scene) || Lightmapping.isRunning ||
                gameObject.scene.name == "MapleStreetBake" || BuildPipeline.isBuildingPlayer) return;
#endif
            var live = LightmapSettings.lightmaps;
            offset = -1;
            for (int i = 0; i <= live.Length - maps.Length; i++)
                if (Match(live, i)) { offset = i; break; }
            if (offset < 0)
            {
                foreach (var a in maps)
                    if (!a.color || !a.direction || !a.mask)
                    {
                        Debug.LogWarning("A Maple Crossing atlas is missing. Re-bake the street.", this);
                        return;
                    }
                offset = live.Length;
                Array.Resize(ref live, offset + maps.Length);
                for (int i = 0; i < maps.Length; i++)
                    live[offset+i] = new LightmapData {
                        lightmapColor = maps[i].color, lightmapDir = maps[i].direction, shadowMask = maps[i].mask
                    };
                LightmapSettings.lightmaps = live;
            }
            foreach (var s in surfaces)
            {
                if (!s.renderer || s.index < 0 || s.index >= maps.Length) continue;
                s.renderer.lightmapIndex = offset + s.index;
                s.renderer.lightmapScaleOffset = s.scaleOffset;
            }
        }
    }
}
