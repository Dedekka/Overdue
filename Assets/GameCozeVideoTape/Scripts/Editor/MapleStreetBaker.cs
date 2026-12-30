using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Overdue.MapleCrossing;
using Object = UnityEngine.Object;

// Generate a disposable, native Unity bake scene from the current Game street.
// Do not edit the lighting copy as a second version of the level.
public static class MapleStreetBaker
{
    const string Scenes = "Assets/GameCozeVideoTape/Scenes/";
    public const string Game = Scenes + "Game.unity";
    public const string Exterior = Scenes + "MapleStreetBake.unity";
    public const string Settings = Scenes + "MapleStreetBake.lighting";
    const string Generated = "Maple Street bake sun";
    const string Pending = "Overdue.MapleStreetBake.Pending";
    const string Source = "Overdue.MapleStreetBake.Source";
    public static string Report {get; private set;}

    static void Require(bool ok, string error)
    {
        if (!ok) throw new InvalidOperationException("Maple Crossing: " + error);
    }

    static GameObject Street(Scene scene) => scene.GetRootGameObjects().Single(r => r.name == "Maple Crossing v2" && r.activeSelf);
    static string Key(Transform t, Transform root) => AnimationUtility.CalculateTransformPath(t, root);
    static Light Sun() => Object.FindObjectsByType<Light>(FindObjectsSortMode.None)
        .Single(l => l.type == LightType.Directional && l.enabled && l.lightmapBakeType == LightmapBakeType.Mixed);
    static bool Foreground(MeshRenderer r, string path)
    {
        // Keep the entire front and both sides of the view, even at grazing window angles.
        // Cull the distant base, grass extensions, rear housing and perimeter trees only from GI.
        if (path.StartsWith("04 Pavement/Ground/")) return false;
        if (path.StartsWith("03 Maple Street/Yards/"))
            return r.name.StartsWith("North lawn") || r.name.StartsWith("West lawn");
        if (path.StartsWith("08 Further along/")) return r.bounds.center.z > 14;
        if (path.StartsWith("07 Trees/")) return r.bounds.max.z >= -15 &&
            r.bounds.min.z <= 84 && r.bounds.min.x < 59 && r.bounds.max.x > -55;
        if (path.StartsWith("04 Pavement/")) return r.bounds.max.x >= -55 && r.bounds.min.x <= 60;
        return true;
    }

    // Only the bake copy contributes GI. The visible Game instance uses the exported atlases.
    public static int Configure(GameObject root, bool baking)
    {
        int count = 0;
        foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
        {
            var obj = r.gameObject;
            var flags = GameObjectUtility.GetStaticEditorFlags(obj);
            var next = flags & ~StaticEditorFlags.ContributeGI;
            if (baking && Foreground(r, Key(r.transform,root.transform)))
            {
                next |= StaticEditorFlags.ContributeGI;
                count++;
            }
            if (baking && r.bounds.max.z < 12.50f && Key(r.transform,root.transform).StartsWith("04 Pavement/"))
            {
                // Behind the storefront plane. Leave continuous stretches in front of windows untouched.
                var so = new SerializedObject(r);
                var scale = so.FindProperty("m_ScaleInLightmap");
                if (scale != null)
                {
                    scale.floatValue = Mathf.Min(scale.floatValue, .125f);
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            // Static batching would remap UV2 before the external atlas offset is known.
            if (!baking) next &= ~StaticEditorFlags.BatchingStatic;
            if (next == flags) continue;
            GameObjectUtility.SetStaticEditorFlags(obj,next);
            if (PrefabUtility.IsPartOfPrefabInstance(obj)) PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
        }
        EditorSceneManager.MarkSceneDirty(root.scene);
        return count;
    }

    // Long, very thin UV charts in the street must not share the unused-looking gaps
    // of an asphalt chart with window frames and other small architectural details.
    static void IsolatePavement(GameObject root)
    {
        var settings = Lightmapping.lightingSettings;
        var defaults = LightmapParameters.GetLightmapParametersForLightingSettings(settings);
        if (!defaults)
            defaults = new SerializedObject(settings).FindProperty("m_LightmapParameters").objectReferenceValue as LightmapParameters;
        Require(defaults, "Missing lightmap parameters on street lighting settings.");
        var groups = new Dictionary<string, LightmapParameters>();
        foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
        {
            if (!GameObjectUtility.AreStaticEditorFlagsSet(renderer.gameObject,StaticEditorFlags.ContributeGI) ||
                !Key(renderer.transform, root.transform).StartsWith("04 Pavement/")) continue;
            var size = renderer.bounds.size;
            float length = Mathf.Max(size.x, size.z);
            float width = Mathf.Min(size.x, size.z);
            if (length < 25f || length < 8f * width) continue;
            string group;
            int tag;
            if (width > 4f)
            {
                if (size.x > size.z) { group = "MainStreet"; tag = 4101; }
                else { group = "MapleStreet"; tag = 4102; }
            }
            else if (width > .5f) { group = "Sidewalks"; tag = 4103; }
            else if (size.y < .02f) { group = "Markings"; tag = 4104; }
            else { group = "Curbs"; tag = 4105; }
            if (!groups.TryGetValue(group, out var param))
            {
                var assetPath = Scenes + "MapleStreetBake_" + group + ".giparams";
                param = AssetDatabase.LoadAssetAtPath<LightmapParameters>(assetPath);
                if (!param)
                {
                    Require(!File.Exists(assetPath), "Unexpected file " + assetPath);
                    param = Object.Instantiate(defaults);
                    param.hideFlags = HideFlags.None;
                    param.name = "MapleStreetBake_" + group;
                    param.bakedLightmapTag = tag;
                    AssetDatabase.CreateAsset(param, assetPath);
                    AssetDatabase.SaveAssetIfDirty(param);
                }
                Require(param.bakedLightmapTag == tag && tag != defaults.bakedLightmapTag, "Conflicting road lightmap tag.");
                groups.Add(group,param);
            }
            using (var so = new SerializedObject(renderer))
            {
                so.FindProperty("m_LightmapParameters").objectReferenceValue = param;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }

    public static void Prepare()
    {
        var scene = SceneManager.GetActiveScene();
        Require(!Lightmapping.isRunning && !EditorApplication.isPlayingOrWillChangePlaymode &&
            SceneManager.sceneCount == 1 && scene.path == Game && !scene.isDirty, "Open only Game and save the scene first.");
        var street = Street(scene);
        var original = Lightmapping.lightingSettings;
        Require(original && Sun().bakingOutput.occlusionMaskChannel == 0, "Expected Game's mixed sun on channel 0.");
        if (File.Exists(Exterior))
            Require(File.ReadAllText(Exterior).Contains("m_Name: " + Generated), "The bake scene is not the generated copy.");
        var settings = AssetDatabase.LoadAssetAtPath<LightingSettings>(Settings);
        if (!settings)
        {
            Require(!File.Exists(Settings),"Unexpected lighting file.");
            settings = Object.Instantiate(original);
            settings.name = "MapleStreetBake";
            settings.realtimeGI = false;
            AssetDatabase.CreateAsset(settings, Settings);
            AssetDatabase.SaveAssetIfDirty(settings);
        }
        Require(settings != original && !settings.realtimeGI && settings.bakedGI,"Use the separate baked-only street settings.");
        // Edit Shape can discard UV2 on renderers that use external lighting in Game.
        // Regenerate just the missing UVs before copying so both scenes use the same mesh.
        bool unwrapped = false;
        foreach (var mesh in street.GetComponentsInChildren<UnityEngine.ProBuilder.ProBuilderMesh>(true))
        {
            var filter = mesh.GetComponent<MeshFilter>();
            if (filter && filter.sharedMesh && !filter.sharedMesh.HasVertexAttribute(VertexAttribute.TexCoord1))
            {
                UnityEditor.ProBuilder.EditorMeshUtility.Optimize(mesh, true);
                EditorUtility.SetDirty(filter.sharedMesh);
                unwrapped = true;
            }
        }
        if (unwrapped)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            Require(EditorSceneManager.SaveScene(scene), "Unable to save the generated street lightmap UVs.");
        }
        int n = street.GetComponentsInChildren<MeshRenderer>(true).Length;
        string originalData = AssetDatabase.GetAssetPath(Lightmapping.lightingDataAsset);
        Require(!string.IsNullOrEmpty(originalData) && originalData.StartsWith(Scenes+"Game/"),"Game lighting data missing.");
        SessionState.SetString(Source,Hash(Game));
        Require(EditorSceneManager.SaveScene(scene, Exterior, true), "Cannot create baking copy.");
        scene = EditorSceneManager.OpenScene(Exterior, OpenSceneMode.Single);
        Require(scene.path == Exterior && SceneManager.sceneCount == 1,"Wrong bake scene.");
        Lightmapping.lightingDataAsset = null;
        Lightmapping.lightingSettings = settings;
        var keep = Street(scene);
        var binder = keep.GetComponent<MapleStreetLightmaps>();
        if (binder) Object.DestroyImmediate(binder);
        var src = Sun();
        var sun = new GameObject(Generated).AddComponent<Light>();
        EditorUtility.CopySerialized(src, sun);
        sun.transform.SetPositionAndRotation(src.transform.position, src.transform.rotation);
        RenderSettings.sun = sun;
        foreach (var go in scene.GetRootGameObjects())
            if (go != keep && go != sun.gameObject) Object.DestroyImmediate(go);
        int contributors = Configure(keep, true);
        IsolatePavement(keep);
        var renderers = keep.GetComponentsInChildren<MeshRenderer>(true);
        Require(renderers.Length == n && contributors > 0 && contributors < n,"Street copy mismatch.");
        Require(renderers.Where(r => r.receiveGI == ReceiveGI.Lightmaps &&
            GameObjectUtility.AreStaticEditorFlagsSet(r.gameObject,StaticEditorFlags.ContributeGI)).All(r =>
            r.GetComponent<MeshFilter>().sharedMesh.HasVertexAttribute(VertexAttribute.TexCoord1)), "Unwrap lightmap UV2 before baking.");
        Require(Lightmapping.lightingSettings == settings && !Lightmapping.lightingDataAsset && Hash(Game)==SessionState.GetString(Source,""), "Lighting isolation failed.");
        Require(EditorSceneManager.SaveScene(scene), "Cannot save street copy.");
        Report = $"Prepared {contributors}/{n} GI renderers, realtime GI {settings.realtimeGI}, roots {scene.rootCount}";
        Debug.Log(Report);
    }

    static string Hash(string path)
    {
        using (var s = File.OpenRead(path))
        using (var alg = System.Security.Cryptography.SHA256.Create())
            return BitConverter.ToString(alg.ComputeHash(s));
    }

    public static void StartStreetBake(bool autoApply)
    {
        var scene = SceneManager.GetActiveScene();
        Require(scene.path == Exterior && SceneManager.sceneCount == 1 && scene.rootCount == 2 &&
            !scene.isDirty && AssetDatabase.GetAssetPath(Lightmapping.lightingSettings) == Settings &&
            !Lightmapping.lightingSettings.realtimeGI && !Lightmapping.lightingDataAsset && Sun().name == Generated, "Prepare a fresh isolated copy first.");
        SessionState.SetBool(Pending,autoApply);
        Require(Lightmapping.BakeAsync(), "Bake did not start.");
    }

    struct Link
    {
        public int index;
        public Vector4 uv;
    }

    public static void Import()
    {
        var scene = SceneManager.GetActiveScene();
        Require(scene.path == Exterior && SceneManager.sceneCount == 1 && !Lightmapping.isRunning &&
            AssetDatabase.GetAssetPath(Lightmapping.lightingDataAsset).StartsWith(Scenes+"MapleStreetBake/"),"Street lighting is not ready.");
        Require(Hash(Game) == SessionState.GetString(Source,""), "Game changed on disk during the bake.");
        var root = Street(scene);
        var maps = LightmapSettings.lightmaps;
        Require(maps.Length>0 && maps.All(l=>l.lightmapColor && l.lightmapDir && l.shadowMask &&
            AssetDatabase.GetAssetPath(l.lightmapColor).StartsWith(Scenes+"MapleStreetBake/")), "Incomplete outdoor atlases.");
        Require(Sun().bakingOutput.occlusionMaskChannel == 0, "Outdoor sun mask channel mismatch.");
        var links = new Dictionary<string,Link>();
        foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
        {
            int id = r.lightmapIndex;
            if (id < 0 || id >= maps.Length) continue;
            links.Add(Key(r.transform,root.transform), new Link { index = id, uv = r.lightmapScaleOffset });
        }
        Require(links.Count>0,"No baked surfaces.");
        MapleStreetUV.Capture(root);
        var atlases = maps.Select(m=>new MapleStreetLightmaps.Atlas {color=m.lightmapColor,direction=m.lightmapDir,mask=m.shadowMask}).ToArray();
        if (scene.isDirty) Require(EditorSceneManager.SaveScene(scene),"Street copy save failed.");
        scene = EditorSceneManager.OpenScene(Game, OpenSceneMode.Single);
        root = Street(scene);
        Require(Sun().bakingOutput.occlusionMaskChannel==0 && Hash(Game)==SessionState.GetString(Source,""),"Game changed.");
        var instances = new List<MapleStreetLightmaps.Surface>();
        foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            if (links.TryGetValue(Key(r.transform,root.transform),out Link entry))
                instances.Add(new MapleStreetLightmaps.Surface { renderer=r,index=entry.index,scaleOffset=entry.uv });
        Require(instances.Count == links.Count,"Street paths changed during bake.");
        var component = root.GetComponent<MapleStreetLightmaps>();
        if (component) component.enabled = false;
        Configure(root,false);
        if (!component) component = root.AddComponent<MapleStreetLightmaps>();
        component.maps = atlases;
        component.surfaces = instances.ToArray();
        component.enabled = true;
        component.Apply();
        EditorUtility.SetDirty(component);
        EditorSceneManager.MarkSceneDirty(scene);
        Report = $"Street ready: {instances.Count} renderers, {atlases.Length} outdoor atlases.";
        Debug.Log(Report);
    }

    [MenuItem("Tools/Maple Crossing/Bake Street Only")]
    static void BakeStreet()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != Game || scene.isDirty || SceneManager.sceneCount != 1)
        {
            EditorUtility.DisplayDialog("Maple Crossing",
                "Откройте только сцену Game и сохраните её перед запеканием улицы.", "OK");
            return;
        }
        Prepare();
        StartStreetBake(true);
    }

    [InitializeOnLoadMethod]
    static void Monitor()
    {
        Lightmapping.bakeCompleted += () =>
        {
            if (!SessionState.GetBool(Pending,false)) return;
            SessionState.SetBool(Pending,false);
            EditorApplication.delayCall += () =>
            {
                if (SceneManager.GetActiveScene().path != Exterior) return;
                Import();
                Debug.Log("Maple Crossing: review the updated lightmaps, then save Game.");
            };
        };
        Lightmapping.bakeCancelled += () =>
        {
            if (!SessionState.GetBool(Pending,false)) return;
            SessionState.SetBool(Pending,false);
            EditorApplication.delayCall += () =>
            {
                var scene = SceneManager.GetActiveScene();
                if (scene.path == Exterior && !scene.isDirty && SceneManager.sceneCount == 1 && !Lightmapping.isRunning)
                    EditorSceneManager.OpenScene(Game, OpenSceneMode.Single);
            };
        };
    }
}
