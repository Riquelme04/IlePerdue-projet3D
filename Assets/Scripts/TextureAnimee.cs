using UnityEngine;

public class TextureAnimee : MonoBehaviour
{
    [Header("Réglages du mouvement")]
    [SerializeField] private Terrain terrain;
    [SerializeField] private int indexLayerSable = 1; // 1 = 2ème texture ajoutée
    [SerializeField] private Vector2 vitesseDefilement = new Vector2(0.05f, 0.05f);

    private Vector2 decalageActuel;

    private void Update()
    {
        if (terrain == null) return;

        TerrainLayer[] layers = terrain.terrainData.terrainLayers;
        if (layers.Length > indexLayerSable)
        {
            decalageActuel += vitesseDefilement * Time.deltaTime;
            layers[indexLayerSable].tileOffset = decalageActuel;
        }
    }
}