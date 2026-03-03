using UnityEngine;
using UnityEditor;

public class TerrainToMeshMenu
{
    [MenuItem("Terrain/Convert terrain to mesh")]
    static void ConvertTerrainToMesh()
    {
        Debug.Log("Menu Clicked!");
        var terrainObj = Selection.activeGameObject;
        if (terrainObj == null || terrainObj.GetComponent<Terrain>() == null)
        {
            Debug.LogError("Please select a Terrain object in Hierarchy.");
            return;
        }

        var terrain = terrainObj.GetComponent<Terrain>();
        var terrainData = terrain.terrainData;
        int vertexCountScale = 4;
        int width = terrainData.heightmapResolution;
        int height = terrainData.heightmapResolution;
        Vector3 size = terrainData.size;
        Vector3 meshScale = new Vector3(
            size.x / (width - 1f) * vertexCountScale,
            1,
            size.z / (height - 1f) * vertexCountScale);

        int w = (width - 1) / vertexCountScale + 1;
        int h = (height - 1) / vertexCountScale + 1;

        Vector3[] vertices = new Vector3[w * h];
        Vector2[] uvs = new Vector2[w * h];

        for (int i = 0; i < w; i++)
            for (int j = 0; j < h; j++)
            {
                int idx = j * w + i;
                float y = terrainData.GetHeight(i * vertexCountScale, j * vertexCountScale);
                vertices[idx] = Vector3.Scale(new Vector3(i, y, j), meshScale);
                uvs[idx] = new Vector2((float)i / (w - 1), (float)j / (h - 1));
            }

        int[] triangles = new int[(w - 1) * (h - 1) * 6];
        int t = 0;
        for (int i = 0; i < w - 1; i++)
            for (int j = 0; j < h - 1; j++)
            {
                int a = j * w + i;
                int b = (j + 1) * w + i;
                int c = (j + 1) * w + i + 1;
                int d = j * w + i + 1;
                triangles[t++] = a; triangles[t++] = b; triangles[t++] = c;
                triangles[t++] = a; triangles[t++] = c; triangles[t++] = d;
            }

        Debug.Log($"Vertices:{vertices.Length} Triangles:{triangles.Length}");

        Mesh mesh = new Mesh();
        mesh.name = "TerrainMesh";
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        string meshPath = "Assets/TerrainMesh.asset";
        AssetDatabase.CreateAsset(mesh, meshPath);
        AssetDatabase.SaveAssets();

        GameObject meshObj = new GameObject("[MeshFromTerrain]");
        meshObj.transform.position = terrainObj.transform.position;

        var renderer = meshObj.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = new Material(Shader.Find("Standard"));

        var mf = meshObj.AddComponent<MeshFilter>();
        mf.sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);

        var mc = meshObj.AddComponent<MeshCollider>();
        mc.sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);

        Debug.Log("[MeshFromTerrain] Finished!");
    }
}