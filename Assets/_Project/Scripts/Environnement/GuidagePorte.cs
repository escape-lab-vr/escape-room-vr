// GuidagePorte.cs
// Rôle : environnement et systèmes (Brunel)
// Aide le joueur à trouver son chemin : quand une porte ZoneDoor se déverrouille,
// une lumière verte s'allume au-dessus et les manettes vibrent doucement.
// (Le voyant rouge/vert et le son de déverrouillage sont déjà dans le prefab ZoneDoor.)
// Ajouté automatiquement par le builder à chaque ZoneDoor.
// Emplacement : Assets/_Project/Scripts/Environnement/GuidagePorte.cs

using UnityEngine;

[RequireComponent(typeof(ZoneDoor))]
public class GuidagePorte : MonoBehaviour
{
    [SerializeField] Light lumiereVerte;
    [SerializeField, Range(0f, 1f)] float amplitude = 0.3f;
    [SerializeField] float dureeVibration = 0.15f;

    ZoneDoor porte;
    ZoneDoor.DoorState etatPrecedent;

    void Awake()
    {
        porte = GetComponent<ZoneDoor>();
    }

    void Start()
    {
        etatPrecedent = porte.Etat;
        if (lumiereVerte != null) lumiereVerte.enabled = porte.Etat != ZoneDoor.DoorState.Verrouillee;
    }

    void Update()
    {
        var etat = porte.Etat;
        if (etat == etatPrecedent) return;
        if (etatPrecedent == ZoneDoor.DoorState.Verrouillee)
            HaptiqueManettes.Vibrer(amplitude, dureeVibration); // la porte vient de se déverrouiller
        if (lumiereVerte != null) lumiereVerte.enabled = etat != ZoneDoor.DoorState.Verrouillee;
        etatPrecedent = etat;
    }
}
