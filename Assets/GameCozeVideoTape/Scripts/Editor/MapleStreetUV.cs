using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using Overdue.MapleCrossing;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Game receives external lightmaps without ContributeGI. ProBuilder strips the
// native mesh's UV2 on a prefab refresh. Keep the actual chart layout used by
// the outdoor bake, including its seams, instead of unwrapping a second time.
[InitializeOnLoad]
internal static class MapleStreetUV
{
    const string FileName = "Assets/GameCozeVideoTape/Scripts/Editor/MapleStreetUV.bytes";
    const int Format = 0x3155564d;
    static bool queued;
    static double due;
    static bool busy;

    static MapleStreetUV()
    {
        EditorSceneManager.sceneOpened += (scene, mode) => Queue();
        PrefabUtility.prefabInstanceUpdated += Changed;
        PrefabUtility.prefabInstanceReverted += Changed;
        UnityEditor.ProBuilder.EditorMeshUtility.meshOptimized += Optimized;
        EditorApplication.playModeStateChanged += mode =>
        {
            if (mode == PlayModeStateChange.EnteredEditMode) Queue();
        };
        Queue();
    }

    static void Changed(GameObject go)
    {
        if (!queued && go && go.transform.root.GetComponent<MapleStreetLightmaps>()) Queue();
    }

    static void Optimized(ProBuilderMesh pb, Mesh mesh)
    {
        if (!queued && !busy && pb && mesh && !mesh.HasVertexAttribute(VertexAttribute.TexCoord1))
            Changed(pb.gameObject);
    }

    static void Queue()
    {
        if (queued || busy) return;
        queued = true;
        due = EditorApplication.timeSinceStartup + 0.35;
        EditorApplication.update += CheckLoaded;
    }

    // delayCall depends on Inspector redraws and may not run with an unfocused editor.
    static void CheckLoaded()
    {
        if (EditorApplication.timeSinceStartup < due || EditorApplication.isUpdating ||
            EditorApplication.isCompiling || Lightmapping.isRunning || BuildPipeline.isBuildingPlayer ||
            EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.sceneCount == 0) return;
        EditorApplication.update -= CheckLoaded;
        queued = false;
        for (int i = 0; i < SceneManager.sceneCount; i++) Restore(SceneManager.GetSceneAt(i));
    }

    static long Key(MeshFilter filter)
    {
        var source = PrefabUtility.GetCorrespondingObjectFromSource(filter);
        return source && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(source, out string guid, out long id) ? id : 0;
    }

    struct Corner
    {
        public Vector3 pos, normal;
        public Vector2 uv, light;
    }

    // Recorded alongside the atlas bindings on each successful street bake.
    internal static void Capture(GameObject root)
    {
        var data = new Dictionary<long, Corner[]>();
        foreach (var pb in root.GetComponentsInChildren<ProBuilderMesh>(true))
        {
            var filter = pb.GetComponent<MeshFilter>();
            var mesh = filter ? filter.sharedMesh : null;
            if (!mesh || !mesh.HasVertexAttribute(VertexAttribute.TexCoord1)) continue;
            long id = Key(filter);
            if (id == 0) continue;
            var v = mesh.vertices;
            var n = mesh.normals;
            var uv = mesh.uv;
            var light = mesh.uv2;
            if (v.Length != n.Length || v.Length != uv.Length || v.Length != light.Length) continue;
            var corners = new Corner[v.Length];
            for (int i = 0; i < v.Length; i++)
                corners[i] = new Corner { pos=v[i], normal=n[i], uv=uv[i], light=light[i] };
            data.Add(id, corners);
        }
        if (data.Count == 0) return;
        using (var buffer = new MemoryStream())
        {
            using (var w = new BinaryWriter(new GZipStream(buffer, CompressionMode.Compress, true)))
            {
                w.Write(Format);
                w.Write(data.Count);
                foreach (var pair in data)
                {
                    w.Write(pair.Key);
                    w.Write(pair.Value.Length);
                    foreach (var c in pair.Value)
                    {
                        w.Write(c.pos.x); w.Write(c.pos.y); w.Write(c.pos.z);
                        w.Write(c.normal.x); w.Write(c.normal.y); w.Write(c.normal.z);
                        w.Write(c.uv.x); w.Write(c.uv.y); w.Write(c.light.x); w.Write(c.light.y);
                    }
                }
            }
            File.WriteAllBytes(FileName, buffer.ToArray());
        }
        AssetDatabase.ImportAsset(FileName);
    }

    static Dictionary<long, Corner[]> Read()
    {
        var data = new Dictionary<long, Corner[]>();
        using (var r = new BinaryReader(new GZipStream(File.OpenRead(FileName), CompressionMode.Decompress)))
        {
            if (r.ReadInt32() != Format) throw new InvalidDataException("Maple Crossing UV cache");
            int count = r.ReadInt32();
            for (int p = 0; p < count; p++)
            {
                long id = r.ReadInt64();
                var corners = new Corner[r.ReadInt32()];
                for (int i = 0; i < corners.Length; i++)
                    corners[i] = new Corner {
                        pos = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()),
                        normal = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()),
                        uv = new Vector2(r.ReadSingle(),r.ReadSingle()),
                        light = new Vector2(r.ReadSingle(),r.ReadSingle())
                    };
                data.Add(id,corners);
            }
        }
        return data;
    }

    // Optimization can permute vertices. Match attributes, not array order.
    static Vector2[] Match(Mesh mesh, Corner[] corners)
    {
        if (corners.Length != mesh.vertexCount) return null;
        var v = mesh.vertices;
        var n = mesh.normals;
        var uv = mesh.uv;
        if (n.Length != v.Length || uv.Length != v.Length) return null;
        var result = new Vector2[v.Length];
        var used = new bool[v.Length];
        for (int i = 0; i < v.Length; i++)
        {
            int k = -1;
            for (int j = 0; j < corners.Length; j++)
            {
                var c = corners[j];
                if (!v[i].Equals(c.pos) || !n[i].Equals(c.normal) || !uv[i].Equals(c.uv)) continue;
                if (k >= 0 && !corners[k].light.Equals(c.light)) return null;
                if (!used[j]) k = j;
            }
            if (k < 0) return null;
            used[k] = true;
            result[i] = corners[k].light;
        }
        return result;
    }

    // ProBuilder's prefab listener increments the mesh version three times even
    // on a pure rebuild. Repair only the in-memory Edit Shape guard of identical,
    // originally editable prefab parts. Do not write overrides to the prefab.
    static class ShapeGuard
    {
        const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;
        static readonly Type Shape = typeof(ProBuilderMesh).Assembly.GetType("UnityEngine.ProBuilder.Shapes.ProBuilderShape");
        static readonly FieldInfo Version = typeof(ProBuilderMesh).GetField("m_VersionIndex", Fields);
        static readonly FieldInfo Original = Shape?.GetField("m_UnmodifiedMeshVersion", Fields);

        public static HashSet<GameObject> EditedParts(GameObject root)
        {
            var edited = new HashSet<GameObject>();
            if (Shape == null || !PrefabUtility.IsPartOfPrefabInstance(root)) return edited;
            foreach (var m in PrefabUtility.GetPropertyModifications(root) ?? Array.Empty<PropertyModification>())
            {
                if (!(m.target is Component c) || !c) continue;
                if (c is ProBuilderMesh && m.propertyPath != "m_VersionIndex" && m.propertyPath != "m_Mesh"
                    && !m.propertyPath.StartsWith("m_Selected", StringComparison.Ordinal) ||
                    c.GetType() == Shape && m.propertyPath != "m_UnmodifiedMeshVersion")
                    edited.Add(c.gameObject);
            }
            return edited;
        }

        public static Component Stale(ProBuilderMesh pb, HashSet<GameObject> edited)
        {
            if (edited == null || Version?.FieldType != typeof(ushort) || Original?.FieldType != typeof(ushort)) return null;
            var shape = pb.GetComponent(Shape);
            if (!shape) return null;
            int current = (ushort)Version.GetValue(pb);
            int previous = (ushort)Original.GetValue(shape);
            if (current <= previous || (current - previous) % 3 != 0) return null;
            var source = PrefabUtility.GetCorrespondingObjectFromSource(pb);
            if (!source || edited.Contains(source.gameObject)) return null;
            var original = source.GetComponent(Shape);
            if (!original || (ushort)Version.GetValue(source) != (ushort)Original.GetValue(original)) return null;
            int baseline = (ushort)Version.GetValue(source);
            return previous >= baseline && (previous - baseline) % 3 == 0 ? shape : null;
        }

        public static void Sync(Component shape, ProBuilderMesh pb) => Original.SetValue(shape, Version.GetValue(pb));
    }

    internal static int Restore(Scene scene, bool updateShapes = true)
    {
        if (busy || !scene.isLoaded || scene.path != MapleStreetBaker.Game || !File.Exists(FileName)) return 0;
        var root = scene.GetRootGameObjects().FirstOrDefault(go => go.GetComponent<MapleStreetLightmaps>());
        if (!root) return 0;
        busy = true;
        int restored = 0;
        try
        {
            Dictionary<long, Corner[]> data = null;
            var edited = updateShapes ? ShapeGuard.EditedParts(root) : null;
            foreach (var pb in root.GetComponentsInChildren<ProBuilderMesh>(true))
            {
                var filter = pb.GetComponent<MeshFilter>();
                var mesh = filter ? filter.sharedMesh : null;
                if (!mesh || !mesh.isReadable) continue;
                bool missing = !mesh.HasVertexAttribute(VertexAttribute.TexCoord1);
                var shape = ShapeGuard.Stale(pb, edited);
                if (!missing && !shape) continue;
                var sourcePath = AssetDatabase.GetAssetPath(mesh);
                if (!string.IsNullOrEmpty(sourcePath) && sourcePath != scene.path) continue;
                if (data == null) data = Read();
                if (!data.TryGetValue(Key(filter), out var corners)) continue;
                var light = Match(mesh, corners);
                if (light == null) continue;
                if (shape) ShapeGuard.Sync(shape, pb);
                if (!missing) continue;
                mesh.uv2 = light;
                mesh.RecalculateUVDistributionMetric(1);
                EditorUtility.SetDirty(mesh);
                restored++;
            }
        }
        finally { busy = false; }
        if (restored != 0 && !BuildPipeline.isBuildingPlayer)
        {
            root.GetComponent<MapleStreetLightmaps>().Apply();
            SceneView.RepaintAll();
        }
        return restored;
    }
}

internal sealed class MapleStreetUVBuild : IProcessSceneWithReport
{
    public int callbackOrder => -1000;
    public void OnProcessScene(Scene scene, BuildReport report) => MapleStreetUV.Restore(scene, false);
}
