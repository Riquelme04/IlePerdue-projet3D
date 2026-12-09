
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class WaterController : MonoBehaviour
{
    [Header("Apparence de l'eau")]
    public Color waterColor = new Color(
        0.05f, 0.55f, 0.70f, 0.85f
    );

    [Range(0f, 1f)]
    public float smoothness = 0.9f;

    [Header("Animation des vagues")]
    public float waveHeight = 0.15f;
    public float waveSpeed = 1.2f;
    public float waveFrequency = 0.4f;

    [Header("Mouvement des textures")]
    public float textureSpeedX = 0.02f;
    public float textureSpeedY = 0.01f;

    private Mesh waterMesh;
    private Vector3[] originalVertices;
    private Vector3[] animatedVertices;
    private Material waterMaterial;

    private void Start()
    {
        // Recuperer le mesh de l'eau
        waterMesh = GetComponent<MeshFilter>().mesh;
        waterMesh.MarkDynamic();

        originalVertices = waterMesh.vertices;
        animatedVertices = new Vector3[originalVertices.Length];

        // Recuperer une instance du materiau
        waterMaterial = GetComponent<MeshRenderer>().material;

        // Appliquer la couleur et la brillance
        if (waterMaterial.HasProperty("_BaseColor"))
            waterMaterial.SetColor("_BaseColor", waterColor);

        if (waterMaterial.HasProperty("_Smoothness"))
            waterMaterial.SetFloat("_Smoothness", smoothness);
    }

    private void Update()
    {
        AnimateWaves();
        AnimateTexture();
    }

    private void AnimateWaves()
    {
        float time = Time.time * waveSpeed;

        for (int i = 0; i < originalVertices.Length; i++)
        {
            Vector3 vertex = originalVertices[i];

            float wave1 = Mathf.Sin(
                vertex.x * waveFrequency + time
            );

            float wave2 = Mathf.Cos(
                vertex.z * waveFrequency + time * 0.8f
            );

            vertex.y += (wave1 + wave2) * waveHeight * 0.5f;

            animatedVertices[i] = vertex;
        }

        waterMesh.vertices = animatedVertices;
        waterMesh.RecalculateNormals();
        waterMesh.RecalculateBounds();
    }

    private void AnimateTexture()
    {
        Vector2 offset = new Vector2(
            Time.time * textureSpeedX,
            Time.time * textureSpeedY
        );

        if (waterMaterial.HasProperty("_BaseMap"))
            waterMaterial.SetTextureOffset("_BaseMap", offset);

        if (waterMaterial.HasProperty("_BumpMap"))
            waterMaterial.SetTextureOffset("_BumpMap", -offset);
    }
}
