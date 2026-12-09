using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(VieRobot3D))]
public class DetecteurSableTerrain : MonoBehaviour
{
    [Header("Configuration du Terrain")]
    [SerializeField] private Terrain terrain;
    [Tooltip("Index de la texture de sable dans Terrain Layers (0 = 1ère texture, 1 = 2ème texture)")]
    [SerializeField] private int indexTextureSable = 1;

    [Header("Sensibilité d'entrée")]
    [Tooltip("Pourcentage minimum de texture de sable sous le joueur (0.9 = bien à l'intérieur de la zone)")]
    [Range(0.5f, 1f)]
    [SerializeField] private float seuilDetection = 0.9f;
    [Tooltip("Temps en secondes pendant lequel le joueur continue d'avancer dans le sable avant d'être piégé")]
    [SerializeField] private float delaiAvantPiege = 0.35f;

    [Header("Aspiration et Réapparition")]
    [SerializeField] private Transform pointReapparition;
    [SerializeField] private float dureeAspiration = 2.5f;
    [SerializeField] private float profondeurDescente = 1.6f;
    [SerializeField] private int degatsPerteVie = 1;

    private Rigidbody rb;
    private Collider playerCollider;
    private VieRobot3D vieRobot;
    private ControleurRobot3D controleur;
    private bool enCoursAspiration = false;
    private float tempsDansLeSable = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
        vieRobot = GetComponent<VieRobot3D>();
        controleur = GetComponent<ControleurRobot3D>();
    }

    private void Update()
    {
        if (enCoursAspiration || terrain == null)
            return;

        if (EstSurTextureSable())
        {
            tempsDansLeSable += Time.deltaTime;

            // Laisse le joueur rentrer pleinement dans la zone avant de déclencher le piège
            if (tempsDansLeSable >= delaiAvantPiege)
            {
                tempsDansLeSable = 0f;
                StartCoroutine(AspirerEtPerdreVie());
            }
        }
        else
        {
            // Réinitialise le compteur s'il ne faisait qu'effleurer le bord
            tempsDansLeSable = 0f;
        }
    }

    private IEnumerator AspirerEtPerdreVie()
    {
        enCoursAspiration = true;

        // 1. Bloque les déplacements et la physique pour que le robot s'enfonce
        if (controleur != null) controleur.enabled = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        if (playerCollider != null) playerCollider.enabled = false;

        Vector3 positionDepart = transform.position;
        Vector3 positionFin = positionDepart + Vector3.down * profondeurDescente;

        // 2. Descente progressive pendant 2.5 secondes
        float tempsEcoule = 0f;
        while (tempsEcoule < dureeAspiration)
        {
            tempsEcoule += Time.deltaTime;
            float progression = tempsEcoule / dureeAspiration;
            transform.position = Vector3.Lerp(positionDepart, positionFin, progression);
            yield return null;
        }

        // 3. Réactive les collisions et la physique
        if (playerCollider != null) playerCollider.enabled = true;
        rb.isKinematic = false;
        if (controleur != null) controleur.enabled = true;

        // 4. Retire 1 vie via VieRobot3D
        if (vieRobot != null)
        {
            vieRobot.SubirDegats(degatsPerteVie);
        }

        // 5. Force la téléportation au point de réapparition
        if (pointReapparition != null)
        {
            transform.position = pointReapparition.position;
            rb.position = pointReapparition.position;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        yield return new WaitForFixedUpdate();

        enCoursAspiration = false;
    }

    private bool EstSurTextureSable()
    {
        TerrainData data = terrain.terrainData;
        Vector3 terrainPos = terrain.transform.position;

        int mapX = Mathf.RoundToInt(((transform.position.x - terrainPos.x) / data.size.x) * data.alphamapWidth);
        int mapZ = Mathf.RoundToInt(((transform.position.z - terrainPos.z) / data.size.z) * data.alphamapHeight);

        if (mapX < 0 || mapX >= data.alphamapWidth || mapZ < 0 || mapZ >= data.alphamapHeight)
            return false;

        float[,,] splatmapData = data.GetAlphamaps(mapX, mapZ, 1, 1);

        if (indexTextureSable < splatmapData.GetLength(2))
        {
            return splatmapData[0, 0, indexTextureSable] >= seuilDetection;
        }

        return false;
    }
}