using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter))]
public class S23_VertexColorGradient : MonoBehaviour
{
    public Color bottomColor = new Color(0.2f, 0.5f, 1f);
    public Color topColor = new Color(1f, 0.4f, 0.7f);
    [SerializeField] Mesh source;

    void OnEnable() { Apply(); }
    void OnValidate() { Apply(); }

    void Apply()
    {
        var mf = GetComponent<MeshFilter>();
        if (source == null) source = mf.sharedMesh;
        if (source == null) return;

        Mesh m = Instantiate(source);
        m.name = source.name + "_VertexColor";
        m.hideFlags = HideFlags.DontSave;

        Vector3[] v = m.vertices;
        float minY = m.bounds.min.y, maxY = m.bounds.max.y;
        Color[] c = new Color[v.Length];
        for (int i = 0; i < v.Length; i++)
        {
            float t = Mathf.InverseLerp(minY, maxY, v[i].y);
            c[i] = Color.Lerp(bottomColor, topColor, t);
        }
        m.colors = c;
        mf.sharedMesh = m;
    }
}