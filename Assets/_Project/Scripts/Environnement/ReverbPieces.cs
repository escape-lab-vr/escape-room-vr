// ReverbPieces.cs
// Rôle : environnement et systèmes (Brunel)
// Audio 3D : chaque pièce du pavillon a sa propre réverbération, comme dans la réalité.
//   - Hall rond de 18 m (terrazzo, deux niveaux ouverts) : longue réverbération (preset Stoneroom, ~2,3 s).
//   - Corridor étroit carrelé : réverbération moyenne (preset Hallway, ~1,5 s).
//   - Labos (meubles, armoires, plafond en dalles) : son sec (preset Room, ~0,4 s).
//   - Dehors : aucune zone, le son reste sec (pas de murs pour réfléchir le son).
// Les zones sont créées automatiquement au lancement de la scène du pavillon :
// aucune modification de la MainScene n'est nécessaire.
// Emplacement : Assets/_Project/Scripts/Environnement/ReverbPieces.cs

using UnityEngine;
using UnityEngine.SceneManagement;

public static class ReverbPieces
{
    // Positions tirées du plan du pavillon (GreyboxPavillonBuilder).
    struct Zone
    {
        public string nom; public Vector3 centre; public float min, max;
        public AudioReverbPreset preset;
        public Zone(string n, Vector3 c, float mi, float ma, AudioReverbPreset p)
        { nom = n; centre = c; min = mi; max = ma; preset = p; }
    }

    static readonly Zone[] Zones =
    {
        new Zone("Reverb_Hall",        new Vector3(0f, 1.75f, 0f),    7.5f, 9.5f, AudioReverbPreset.Stoneroom),
        new Zone("Reverb_Corridor_O",  new Vector3(12.5f, 1.35f, 0f), 2.0f, 3.5f, AudioReverbPreset.Hallway),
        new Zone("Reverb_Corridor_E",  new Vector3(20.5f, 1.35f, 0f), 2.0f, 3.5f, AudioReverbPreset.Hallway),
        new Zone("Reverb_Labo_1",      new Vector3(18f, 1.5f, 5.7f),  3.5f, 5.0f, AudioReverbPreset.Room),
        new Zone("Reverb_Labo_2",      new Vector3(29f, 1.5f, 5.7f),  3.5f, 5.0f, AudioReverbPreset.Room),
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Demarrer()
    {
        SceneManager.sceneLoaded -= SurChargement;
        SceneManager.sceneLoaded += SurChargement;
        Installer();
    }

    static void SurChargement(Scene scene, LoadSceneMode mode) => Installer();

    static void Installer()
    {
        // Seulement dans une scène qui contient le pavillon (son système d'ambiance).
        var sequence = Object.FindFirstObjectByType<SequenceAmbiance>();
        if (sequence == null) return;
        // Déjà en place (zones posées à la main ou scène rechargée) : ne rien dupliquer.
        if (GameObject.Find("Reverb_Pieces") != null) return;

        // Les positions sont exprimées dans le repère du pavillon (au cas où il serait déplacé).
        var pavillon = GameObject.Find("Greybox_Pavillon");
        var racine = new GameObject("Reverb_Pieces");
        foreach (var z in Zones)
        {
            var go = new GameObject(z.nom);
            go.transform.SetParent(racine.transform, false);
            go.transform.position = pavillon != null ? pavillon.transform.TransformPoint(z.centre) : z.centre;
            var zone = go.AddComponent<AudioReverbZone>();
            zone.minDistance = z.min;
            zone.maxDistance = z.max;
            zone.reverbPreset = z.preset;
        }
    }
}
