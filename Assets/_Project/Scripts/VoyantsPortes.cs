using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Ajoute au-dessus de chaque porte (ZoneDoor de Brunel) un grand bandeau lumineux bien visible dans le casque :
// rouge tant que la porte est verrouillée, vert dès qu'elle se déverrouille.
// Le petit voyant rouge des lecteurs de carte passe aussi au vert quand la carte ouvre la porte.
// Les lumières en temps réel se voient mal sur le Quest : ce bandeau est un objet qui brille, pas une lampe.
// À mettre sur le GameManager (ou n'importe quel objet actif de la MainScene).
public class VoyantsPortes : MonoBehaviour
{
    [Header("Bandeau")]
    [SerializeField] private float barHeight = 0.08f;
    [SerializeField] private float barDepth = 0.05f;
    [Tooltip("Largeur du bandeau, en proportion de la largeur de la porte.")]
    [SerializeField] private float widthRatio = 0.6f;
    [Tooltip("Hauteur du bandeau au-dessus du haut de la porte.")]
    [SerializeField] private float gapAboveDoor = 0.12f;

    [Header("Couleurs")]
    [SerializeField] private Color lockedColor = new Color(1f, 0.1f, 0.1f);
    [SerializeField] private Color openColor = new Color(0.1f, 1f, 0.2f);
    [SerializeField] private float glow = 3f;

    [Header("Lecteurs de carte")]
    [Tooltip("Début du nom des lecteurs de carte de Brunel (leur petit voyant s'appelle « Voyant »).")]
    [SerializeField] private string readerNamePrefix = "Lecteur_Carte";
    [Tooltip("Distance maximale entre un lecteur et sa porte.")]
    [SerializeField] private float maxReaderDistance = 4f;

    private class DoorBar
    {
        public ZoneDoor door;
        public Renderer bar;
        public bool isGreen;
    }

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    private readonly List<DoorBar> bars = new List<DoorBar>();
    private MaterialPropertyBlock block;

    private void Start() // crée un bandeau au-dessus de chaque porte de la scène
    {
        block = new MaterialPropertyBlock();

        ZoneDoor[] doors = FindObjectsByType<ZoneDoor>(FindObjectsSortMode.None);

        foreach (ZoneDoor door in doors)
        {
            Renderer bar = CreateBar(door);

            if (bar == null)
            {
                continue;
            }

            DoorBar doorBar = new DoorBar();
            doorBar.door = door;
            doorBar.bar = bar;
            doorBar.isGreen = door.Etat != ZoneDoor.DoorState.Verrouillee;

            SetColor(bar, doorBar.isGreen ? openColor : lockedColor);
            bars.Add(doorBar);
        }

        Debug.Log($"VoyantsPortes : {bars.Count} bandeaux lumineux ajoutés au-dessus des portes.");

        AddCardReaderLights(doors);
    }

    private void AddCardReaderLights(ZoneDoor[] doors) // le voyant rouge de chaque lecteur de carte suit l'état de sa porte
    {
        int count = 0;
        Transform[] allTransforms = FindObjectsByType<Transform>(FindObjectsSortMode.None);

        foreach (Transform reader in allTransforms)
        {
            if (!reader.name.StartsWith(readerNamePrefix))
            {
                continue;
            }

            Transform led = reader.Find("Voyant");

            if (led == null)
            {
                continue;
            }

            Renderer ledRenderer = led.GetComponent<Renderer>();
            ZoneDoor nearestDoor = FindNearestDoor(doors, reader.position);

            if (ledRenderer == null || nearestDoor == null)
            {
                continue;
            }

            DoorBar readerLight = new DoorBar();
            readerLight.door = nearestDoor;
            readerLight.bar = ledRenderer;
            readerLight.isGreen = nearestDoor.Etat != ZoneDoor.DoorState.Verrouillee;

            SetColor(ledRenderer, readerLight.isGreen ? openColor : lockedColor);
            bars.Add(readerLight);
            count++;
        }

        Debug.Log($"VoyantsPortes : {count} voyants de lecteurs de carte reliés à leur porte.");
    }

    private ZoneDoor FindNearestDoor(ZoneDoor[] doors, Vector3 position) // porte la plus proche du lecteur (dans un rayon limité)
    {
        ZoneDoor nearest = null;
        float bestDistance = maxReaderDistance;

        foreach (ZoneDoor door in doors)
        {
            float distance = Vector3.Distance(door.transform.position, position);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = door;
            }
        }

        return nearest;
    }

    private void Update() // passe le bandeau au vert dès que sa porte se déverrouille
    {
        foreach (DoorBar doorBar in bars)
        {
            if (doorBar.door == null)
            {
                continue;
            }

            bool shouldBeGreen = doorBar.door.Etat != ZoneDoor.DoorState.Verrouillee;

            if (shouldBeGreen == doorBar.isGreen)
            {
                continue;
            }

            doorBar.isGreen = shouldBeGreen;
            SetColor(doorBar.bar, shouldBeGreen ? openColor : lockedColor);
        }
    }

    private Renderer CreateBar(ZoneDoor door) // place un bandeau centré au-dessus de la porte
    {
        Renderer[] renderers = door.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            return null;
        }

        Transform doorTransform = door.transform;
        Bounds localBounds = GetLocalBounds(doorTransform, renderers);
        Material baseMaterial = FindGlowMaterial(door, renderers);

        GameObject barObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barObject.name = "Bandeau_Voyant";
        Destroy(barObject.GetComponent<Collider>());

        barObject.transform.SetParent(doorTransform, false);

        float width = Mathf.Max(localBounds.size.x, localBounds.size.z) * widthRatio;
        bool alongX = localBounds.size.x >= localBounds.size.z;
        Vector3 center = localBounds.center;
        center.y = localBounds.max.y + gapAboveDoor;

        barObject.transform.localPosition = center;
        barObject.transform.localRotation = Quaternion.identity;
        barObject.transform.localScale = alongX ? new Vector3(width, barHeight, barDepth) : new Vector3(barDepth, barHeight, width);

        Renderer bar = barObject.GetComponent<Renderer>();

        if (baseMaterial != null)
        {
            bar.sharedMaterial = baseMaterial;
        }

        return bar;
    }

    private Bounds GetLocalBounds(Transform doorTransform, Renderer[] renderers) // boîte de la porte dans son propre repère
    {
        Bounds localBounds = new Bounds();
        bool started = false;

        foreach (Renderer renderer in renderers)
        {
            Bounds world = renderer.bounds;
            Vector3 min = world.min;
            Vector3 max = world.max;

            for (int i = 0; i < 8; i++)
            {
                float x = (i & 1) == 0 ? min.x : max.x;
                float y = (i & 2) == 0 ? min.y : max.y;
                float z = (i & 4) == 0 ? min.z : max.z;
                Vector3 local = doorTransform.InverseTransformPoint(new Vector3(x, y, z));

                if (!started)
                {
                    localBounds = new Bounds(local, Vector3.zero);
                    started = true;
                }
                else
                {
                    localBounds.Encapsulate(local);
                }
            }
        }

        return localBounds;
    }

    private Material FindGlowMaterial(ZoneDoor door, Renderer[] renderers) // reprend le matériau du petit voyant de Brunel (il sait briller)
    {
        FieldInfo voyantField = typeof(ZoneDoor).GetField("voyant", BindingFlags.NonPublic | BindingFlags.Instance);

        if (voyantField != null)
        {
            Renderer voyant = voyantField.GetValue(door) as Renderer;

            if (voyant != null)
            {
                return voyant.sharedMaterial;
            }
        }

        foreach (Renderer renderer in renderers)
        {
            if (renderer.name.Contains("Voyant"))
            {
                return renderer.sharedMaterial;
            }
        }

        return renderers[0].sharedMaterial;
    }

    private void SetColor(Renderer bar, Color color) // même méthode que le voyant des portes de Brunel
    {
        bar.GetPropertyBlock(block);
        block.SetColor(BaseColorId, color);
        block.SetColor(EmissionId, color * glow);
        bar.SetPropertyBlock(block);
    }
}
