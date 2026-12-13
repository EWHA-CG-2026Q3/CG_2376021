using System.Collections.Generic;
using UnityEngine;

// New final object: layered, bevelled star-shaped astronomical marker.
// Each quad owns its vertices: normals break at the facets and UV seams.
[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_StarDialMesh : MonoBehaviour
{
    [Range(5, 16)] public int points = 8;
    [Range(.4f, 1.5f)] public float radius = .85f;
    [Range(.2f, .9f)] public float innerRatio = .72f;
    Mesh owned;
    bool dirty;
    void OnEnable() { Rebuild(); }
    void OnValidate() { dirty = true; }
    void Update() { if (dirty) { dirty = false; Rebuild(); } }
    public void Rebuild()
    {
        points = Mathf.Clamp(points, 5, 16);
        var v = new List<Vector3>(); var uv = new List<Vector2>(); var tris = new List<int>();
        float[] y = { 0, .12f, .2f, .55f, .65f, .72f };
        float[] r = { 1.05f, 1.05f, .7f, .7f, 1f, .92f };
        int n = points * 2;
        for (int level = 0; level < y.Length - 1; level++)
        for (int j = 0; j < n; j++)
        {
            Vector3 a = Ring(j, n, r[level], y[level]);
            Vector3 b = Ring(j + 1, n, r[level], y[level]);
            Vector3 c = Ring(j + 1, n, r[level + 1], y[level + 1]);
            Vector3 d = Ring(j, n, r[level + 1], y[level + 1]);
            Quad(v, uv, tris, a, d, c, b);
        }
        for (int j = 0; j < n; j++)
        {
            int k = v.Count;
            v.Add(new Vector3(0, .72f, 0));
            v.Add(Ring(j + 1, n, .92f, .72f)); v.Add(Ring(j, n, .92f, .72f));
            for (int h = 0; h < 3; h++) { Vector3 p = v[k+h]; uv.Add(new Vector2(p.x, p.z) * .5f + Vector2.one * .5f); tris.Add(k+h); }
        }
        if (owned == null) owned = new Mesh { name = "Final_StarDial_Procedural", hideFlags = HideFlags.DontSave };
        owned.Clear(); owned.SetVertices(v); owned.SetUVs(0, uv); owned.subMeshCount=2;
        int sides=n*(y.Length-1)*6;
        owned.SetTriangles(tris.GetRange(0,sides),0);owned.SetTriangles(tris.GetRange(sides,tris.Count-sides),1);
        owned.RecalculateNormals(); owned.RecalculateTangents(); owned.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = owned;
    }
    Vector3 Ring(int j, int n, float r, float y)
    {
        float a = 2 * Mathf.PI * j / n;
        float rr = radius * r * ((j % 2 == 0) ? 1 : innerRatio);
        return new Vector3(Mathf.Cos(a)*rr, y, Mathf.Sin(a)*rr);
    }
    static void Quad(List<Vector3> v, List<Vector2> uv, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int k = v.Count; v.AddRange(new[]{a,b,c,d});
        uv.AddRange(new[]{new Vector2(0,0),new Vector2(0,1),new Vector2(1,1),new Vector2(1,0)});
        t.AddRange(new[]{k,k+1,k+2,k,k+2,k+3});
    }
    void OnDestroy() { if (owned != null) { if (Application.isPlaying) Destroy(owned); else DestroyImmediate(owned); } }
}
