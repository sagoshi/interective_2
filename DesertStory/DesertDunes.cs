using UnityEngine;

[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class DesertDunes : MonoBehaviour
{
    [SerializeField] private int landscape;
    private Mesh surface;

    private void OnEnable()
    {
        const int columns = 48, rows = 45;
        var vertices = new Vector3[columns * rows * 6];
        var indices = new int[vertices.Length];
        var points = new Vector3[columns + 1, rows + 1];
        for (int row = 0; row <= rows; row++)
        for (int col = 0; col <= columns; col++)
        {
            float x = (col - columns / 2) * 2.5f;
            float z = row * 2f - 20f;
            float phase = landscape * 2.7f;
            float wave = Mathf.Sin(z * .34f + Mathf.Sin(x * .12f + phase) * 1.6f + phase);
            float height = Mathf.Pow(.5f + .5f * wave, 1.65f)
                * (2.5f + 3.5f * Mathf.PerlinNoise(x * .055f + 6f, z * .048f + phase));
            float distance = Mathf.Max(Mathf.Abs(x) - 7f, z - 5f);
            points[col,row] = new Vector3(x, -.04f + height * Mathf.SmoothStep(0f, 1f, distance / 14f), z);
        }
        int n = 0;
        for (int row = 0; row < rows; row++)
        for (int col = 0; col < columns; col++)
        {
            var a = points[col,row]; var b = points[col,row+1];
            var c = points[col+1,row+1]; var d = points[col+1,row];
            vertices[n++] = a; vertices[n++] = b; vertices[n++] = c;
            vertices[n++] = a; vertices[n++] = c; vertices[n++] = d;
        }
        for (int i = 0; i < indices.Length; i++) indices[i] = i;
        surface = new Mesh { name = "사구 지형", hideFlags = HideFlags.DontSave };
        surface.vertices = vertices;
        surface.triangles = indices;
        surface.RecalculateNormals();
        surface.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = surface;
    }

    private void OnDisable()
    {
        if (surface == null) return;
        GetComponent<MeshFilter>().sharedMesh = null;
        if (Application.isPlaying) Destroy(surface);
        else DestroyImmediate(surface);
    }
}
