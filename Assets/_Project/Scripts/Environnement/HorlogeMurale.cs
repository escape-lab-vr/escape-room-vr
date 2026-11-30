// HorlogeMurale.cs
// Rôle : environnement et systèmes (Brunel)
// Horloge murale qui donne la vraie heure (heure de l'appareil), avec trotteuse.
// Si les aiguilles tournent à l'envers, mettre « sens » à 1 dans l'Inspector.
// Emplacement : Assets/_Project/Scripts/Environnement/HorlogeMurale.cs

using UnityEngine;

public class HorlogeMurale : MonoBehaviour
{
    [SerializeField] Transform aiguilleHeures;
    [SerializeField] Transform aiguilleMinutes;
    [SerializeField] Transform aiguilleSecondes;
    [SerializeField] float sens = -1f;

    void Update()
    {
        var t = System.DateTime.Now;
        float s = t.Second;
        float m = t.Minute + s / 60f;
        float h = (t.Hour % 12) + m / 60f;
        Tourner(aiguilleSecondes, s * 6f);
        Tourner(aiguilleMinutes, m * 6f);
        Tourner(aiguilleHeures, h * 30f);
    }

    void Tourner(Transform aiguille, float angle)
    {
        if (aiguille != null) aiguille.localRotation = Quaternion.Euler(0f, 0f, sens * angle);
    }
}
