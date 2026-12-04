// SecuriteChute.cs
// Rôle : environnement et systèmes (Brunel)
// Filet de sécurité : si le joueur passe quand même sous le niveau du hall (chute dans le puits de
// l'escalier, trou dans un collider, téléportation ratée...), il est ramené dans le hall, face à
// l'entrée, au lieu de rester bloqué au sous-sol ou de tomber à l'infini.
// Créé automatiquement au lancement de la scène du pavillon : rien à ajouter dans la MainScene.
// Emplacement : Assets/_Project/Scripts/Environnement/SecuriteChute.cs

using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SecuriteChute : MonoBehaviour
{
    // Repères du plan du pavillon (GreyboxPavillonBuilder) : sol du hall à Y = 0, rayon 9 m.
    const float RayonHall = 9.3f;              // le hall rond (l'entrée en contrebas est au-delà : rien à surveiller)
    const float SeuilHall = -1.0f;             // pieds 1 m sous le sol du hall : le joueur est tombé
    const float SeuilAbsolu = -6f;             // n'importe où : chute dans le vide
    static readonly Vector3 PointRetour = new Vector3(0f, 0.05f, 6.3f); // hall, entre le puits et l'entrée

    XROrigin joueur;
    Transform pavillon;
    float prochaineRecherche;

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
        if (Object.FindFirstObjectByType<SequenceAmbiance>() == null) return; // seulement avec le pavillon
        if (Object.FindFirstObjectByType<SecuriteChute>() != null) return;
        new GameObject("Securite_Chute").AddComponent<SecuriteChute>();
    }

    void Update()
    {
        if (joueur == null)
        {
            if (Time.time < prochaineRecherche) return;
            prochaineRecherche = Time.time + 1f;
            joueur = FindFirstObjectByType<XROrigin>();
            var p = GameObject.Find("Greybox_Pavillon");
            pavillon = p != null ? p.transform : null;
            if (joueur == null) return;
        }

        Vector3 pieds = joueur.transform.position;
        Vector3 local = pavillon != null ? pavillon.InverseTransformPoint(pieds) : pieds;
        float rayon = new Vector2(local.x, local.z).magnitude;
        bool tombeDansLeHall = rayon < RayonHall && local.y < SeuilHall;
        if (tombeDansLeHall || local.y < SeuilAbsolu) Ramener();
    }

    void Ramener()
    {
        Vector3 cible = pavillon != null ? pavillon.TransformPoint(PointRetour) : PointRetour;
        // Le CharacterController empêche de déplacer le joueur d'un coup : on le coupe le temps du déplacement.
        var cc = joueur.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        // Décale l'origine pour que la tête (et non le centre de la pièce réelle) arrive au point de retour.
        Vector3 decalage = joueur.Camera != null ? joueur.Camera.transform.position - joueur.transform.position : Vector3.zero;
        decalage.y = 0f;
        joueur.transform.position = cible - decalage;
        if (cc != null) cc.enabled = true;
        Debug.Log("Sécurité : le joueur est tombé, il est ramené dans le hall.");
    }
}
