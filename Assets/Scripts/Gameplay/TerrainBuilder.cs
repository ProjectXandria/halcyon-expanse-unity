using UnityEngine;

namespace Halcyon.Gameplay
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
    public class TerrainBuilder : MonoBehaviour
    {
        public Core.BiomeType biome = Core.BiomeType.Temperate;
        public int seed = 1337;
        public float size = 240f;
        public float step = 1.5f;
        public float heightAmp = 5.5f;

        Core.WorldGenerator gen;

        public float HeightAt(float x, float z) { return gen.HeightAt(x, z); }

        public void Build()
        {
            gen = new Core.WorldGenerator(seed, heightAmp);
            int n = Mathf.RoundToInt(size / step) + 1;
            var verts = new Vector3[n * n];
            var normals = new Vector3[n * n];
            var colors = new Color[n * n];
            var uvs = new Vector2[n * n];
            for (int iz = 0; iz < n; iz++)
            {
                for (int ix = 0; ix < n; ix++)
                {
                    float x = -size * 0.5f + ix * step;
                    float z = -size * 0.5f + iz * step;
                    float y = gen.HeightAt(x, z);
                    int i = iz * n + ix;
                    verts[i] = new Vector3(x, y, z);
                    float hx = gen.HeightAt(x + 0.7f, z) - gen.HeightAt(x - 0.7f, z);
                    float hz = gen.HeightAt(x, z + 0.7f) - gen.HeightAt(x, z - 0.7f);
                    normals[i] = new Vector3(-hx, 1.4f, -hz).normalized;
                    Core.Rgb c = gen.GroundColor(biome, x, z, y, normals[i].y);
                    colors[i] = new Color(c.R, c.G, c.B);
                    uvs[i] = new Vector2(x / 6f, z / 6f);
                }
            }
            var tris = new int[(n - 1) * (n - 1) * 6];
            int k = 0;
            for (int iz = 0; iz < n - 1; iz++)
            {
                for (int ix = 0; ix < n - 1; ix++)
                {
                    int a = iz * n + ix, b = a + 1, c2 = a + n, d = a + n + 1;
                    tris[k++] = a; tris[k++] = b; tris[k++] = c2;
                    tris[k++] = b; tris[k++] = d; tris[k++] = c2;
                }
            }
            var mesh = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.vertices = verts;
            mesh.normals = normals;
            mesh.colors = colors;
            mesh.uv = uvs;
            mesh.triangles = tris;
            GetComponent<MeshFilter>().sharedMesh = mesh;
            GetComponent<MeshCollider>().sharedMesh = mesh;

            Material mat = Resources.Load<Material>("Materials/VertexColorTerrain");
            if (mat == null) mat = new Material(Shader.Find("Halcyon/VertexColorTerrain"));
            GetComponent<MeshRenderer>().sharedMaterial = mat;
        }
    }
}
