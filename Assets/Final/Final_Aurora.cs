using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_Aurora : MonoBehaviour
{
    [Range(4, 160)] public int uSegments = 100;
    [Range(1, 20)] public int vSegments = 10;
    public float width = 30f;
    public float height = 10f;
    public float bottomSway = 2f;
    public float topSway = 5f;
    public float speed = 0.5f;
    [Range(0f, 1f)] public float heightNoise = 0.5f;
    public float bottomWave = 0.8f;
    public float rayCount = 40f;
    public Color bottomColor = new Color(0.2f, 1f, 0.6f, 1f);
    public Color topColor = new Color(1f, 0.5f, 0.8f, 1f);

    Mesh mesh;

    void OnEnable()
    {
        mesh = new Mesh();
        mesh.name = "Aurora";
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    void Update()
    {
        BuildMesh();
#if UNITY_EDITOR
        if (!Application.isPlaying) UnityEditor.SceneView.RepaintAll();
#endif
    }

    Vector3 Bezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float u)
    {
        float a = 1 - u;
        return a * a * a * p0 + 3 * a * a * u * p1 + 3 * a * u * u * p2 + u * u * u * p3;
    }

    void BuildMesh()
    {
        float t = Time.realtimeSinceStartup * speed;
        float w = width * 0.5f;

        Vector3 b0 = new Vector3(-w, 0, 0);
        Vector3 b1 = new Vector3(-w / 3, 0, bottomSway * Mathf.Sin(t));
        Vector3 b2 = new Vector3(w / 3, 0, bottomSway * Mathf.Sin(t + 2f));
        Vector3 b3 = new Vector3(w, 0, 0);

        Vector3 t0 = new Vector3(-w, height, topSway * Mathf.Sin(t * 0.7f + 1f));
        Vector3 t1 = new Vector3(-w / 3, height, topSway * Mathf.Sin(t * 1.3f + 3f));
        Vector3 t2 = new Vector3(w / 3, height, topSway * Mathf.Sin(t * 0.9f + 5f));
        Vector3 t3 = new Vector3(w, height, topSway * Mathf.Sin(t * 1.1f));

        int uCount = uSegments + 1;
        int vCount = vSegments + 1;
        Vector3[] vertices = new Vector3[uCount * vCount];
        Vector2[] uv = new Vector2[vertices.Length];
        Color[] colors = new Color[vertices.Length];

        for (int i = 0; i < uCount; i++)
        {
            float u = (float)i / uSegments;
            Vector3 bottom = Bezier(b0, b1, b2, b3, u);
            Vector3 top = Bezier(t0, t1, t2, t3, u);

            float n = Mathf.PerlinNoise(u * 3f + t * 0.3f, 0.5f);
            float heightScale = 1f - heightNoise + heightNoise * 2f * n;
            float lift = bottomWave * Mathf.Sin(u * 8f + t * 1.5f);
            float edgeU = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * u)), 1.5f);
            float ray = 0.5f + 0.5f * Mathf.Sin(u * rayCount + t * 2f) * Mathf.PerlinNoise(u * 10f, t * 0.5f);

            for (int j = 0; j < vCount; j++)
            {
                float v = (float)j / vSegments;
                int index = j * uCount + i;
                Vector3 p = Vector3.Lerp(bottom, top, v);
                p.y = p.y * heightScale + lift;
                vertices[index] = p;
                uv[index] = new Vector2(u, v);

                float fadeV = Mathf.SmoothStep(0f, 1f, v / 0.15f) * Mathf.Pow(1f - v, 1.5f);
                Color c = Color.Lerp(bottomColor, topColor, v);
                c.a = edgeU * fadeV * ray;
                colors[index] = c;
            }
        }

        int[] triangles = new int[uSegments * vSegments * 6];
        int k = 0;
        for (int j = 0; j < vSegments; j++)
        {
            for (int i = 0; i < uSegments; i++)
            {
                int a = j * uCount + i;
                int b = a + 1;
                int c = a + uCount;
                int d = c + 1;
                triangles[k++] = a; triangles[k++] = c; triangles[k++] = b;
                triangles[k++] = b; triangles[k++] = c; triangles[k++] = d;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.colors = colors;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}