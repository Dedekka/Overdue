using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace Overdue.MapleCrossing
{
    // One uniform for the entire Maple street shader, including unbaked props.
    // No material instances or per-renderer property blocks are needed.
    [ExecuteAlways, DisallowMultipleComponent, AddComponentMenu("Lighting/Maple Street Shadows")]
    public sealed class MapleStreetShadows : MonoBehaviour
    {
        const float DefaultDepth = 0.65f;
        static readonly int Offset = Shader.PropertyToID("_OverdueMapleShadowOffset");
        static readonly List<MapleStreetShadows> Active = new List<MapleStreetShadows>();

        [SerializeField, Range(0f, 1f)]
        [Tooltip("Shadow contrast across Maple Crossing. Zero keeps the original baked shadows. The warm facade fill is independent.")]
        float shadowDepth = DefaultDepth;

        public float ShadowDepth
        {
            get => shadowDepth;
            set
            {
                shadowDepth = Mathf.Clamp01(value);
                if (isActiveAndEnabled) Publish();
            }
        }

        void OnEnable() => Publish();

        void OnDisable()
        {
            if (Active.Remove(this)) Refresh();
        }

        void Publish()
        {
            Active.Remove(this);
            Active.Add(this);
            Refresh();
        }

        static void Refresh()
        {
            // When editing the street in Prefab Mode, prefer its own value.
            // Ignore thumbnails and other preview scenes. Restore Game on close.
            float depth = DefaultDepth;
#if UNITY_EDITOR
            var stage = Application.isPlaying ? null : PrefabStageUtility.GetCurrentPrefabStage();
            bool foundScene = false;
#endif
            for (int i = Active.Count - 1; i >= 0; --i)
            {
                var item = Active[i];
                if (!item || !item.isActiveAndEnabled) continue;
#if UNITY_EDITOR
                var scene = item.gameObject.scene;
                if (stage != null && scene == stage.scene)
                {
                    depth = item.shadowDepth;
                    break;
                }
                if (foundScene || !scene.IsValid() || EditorSceneManager.IsPreviewScene(scene)) continue;
                foundScene = true;
                depth = item.shadowDepth;
#else
                depth = item.shadowDepth;
                break;
#endif
            }
            // An unset global has value zero, so isolated material previews use 0.65.
            Shader.SetGlobalFloat(Offset, depth - DefaultDepth);
        }

#if UNITY_EDITOR
        // Validation can happen on a worker thread. Update the shader on the
        // next main-thread editor tick, including Inspector drag and Undo.
        bool pending;
        void OnValidate() => pending = true;

        void Update()
        {
            if (!pending) return;
            pending = false;
            Publish();
            SceneView.RepaintAll();
        }
#endif
    }
}
